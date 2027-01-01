using AlMamoun.Application.Accounts;
using AlMamoun.Application.Customers;
using AlMamoun.Contracts.DTOs.Accounts;
using AlMamoun.Contracts.DTOs.Customers;
using AlMamoun.Contracts.DTOs.Import;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Customers;

namespace AlMamoun.Application.Import;

/// <summary>استيراد الزبائن. المطابقة بالاسم، والحساب من الملف أو جديد تحت حساب رئيسي. المصدر: الوثائق الرسمية.</summary>
public sealed class CustomerImporter(
    IRepository<Customer> customers,
    IRepository<Account> accounts,
    IRepository<Currency> currencies,
    IRepository<JournalEntry> entries,
    CustomerService customerService,
    AccountService accountService,
    IUnitOfWork unitOfWork,
    ImportRunner runner)
{
    private const string AccountMark = "<acc>";

    internal async Task<ImportReport> ImportAsync(Stream file, CustomerImportRequest r, CancellationToken ct)
    {
        var table = await ImportTable.ReadAsync(file, r, ImportKind.Customers, AccountMark, ct);
        var hasParentColumn = table.Has(ImportColumn.ParentCode) || table.Has(ImportColumn.ParentName);
        if (r.UpdateSameAccount && (r.UpdateSameName || r.Accounts != CustomerImportAccounts.CodeInFile))
            throw new DomainException("ImportUpdate", Messages.ImportUpdateConflict);
        if (r.Accounts == CustomerImportAccounts.CodeInFile && !table.Has(ImportColumn.AccountCode))
            throw new DomainException("ImportColumn", Messages.ImportColumnRequired, ImportColumn.AccountCode.ToText());
        if (r.Accounts == CustomerImportAccounts.CodeInFile && (r.ParentCodeStart < 1 || r.ParentCodeLength < 1))
            throw new DomainException("ImportParentCode", Messages.ImportParentCodeInvalid);
        if (r.Accounts == CustomerImportAccounts.ParentInFile && !hasParentColumn)
            throw new DomainException("ImportColumn", Messages.ImportColumnRequired, $"{ImportColumn.ParentCode.ToText()} / {ImportColumn.ParentName.ToText()}");
        if (r.Accounts != CustomerImportAccounts.ParentInFile && hasParentColumn)
            throw new DomainException("ImportColumn", Messages.ImportParentColumns);
        if (r.Accounts == CustomerImportAccounts.UnderParent && (r.ParentAccountId ?? Guid.Empty) == Guid.Empty)
            throw new DomainException("ImportParent", Messages.ImportParentRequired);
        return await runner.RunAsync(failed => StudyAsync(table, r, failed, ct), r.Preview, r.SkipFailed, ct);
    }

    private sealed record Known(Guid Id, string Code, string Name, Guid ParentId, AccountType Type, bool HasMovements);

    private async Task<List<ImportStep>> StudyAsync(ImportTable table, CustomerImportRequest r, IReadOnlyDictionary<int, string> failed, CancellationToken ct)
    {
        var used = (await entries.Query().SelectMany(e => e.Lines).Select(l => l.AccountId).Distinct().ToListAsync(ct)).ToHashSet();
        var cards = await accounts.Query().AsNoTracking().OrderBy(a => a.Number).Select(a => new { a.Id, a.Code, a.Name, a.ParentId, a.Type, a.FinalAccountId }).ToListAsync(ct);
        var tree = new AccountBook(cards.Select(a => new Known(a.Id, a.Code, a.Name, a.ParentId, a.Type, used.Contains(a.Id))));
        var finalId = cards.Where(a => a.Type == AccountType.Final && a.ParentId == Guid.Empty).Select(a => (Guid?)a.Id).FirstOrDefault();
        var currencyOf = (await currencies.Query().AsNoTracking().ToListAsync(ct)).DistinctBy(c => c.Code, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(c => c.Code, c => c.Id, StringComparer.OrdinalIgnoreCase);
        var old = await customers.Query().AsNoTracking().OrderBy(c => c.Number).Select(c => new { c.Id, Name = c.CustomerName, c.AccountId, c.Barcode }).ToListAsync(ct);
        var byName = old.DistinctBy(c => c.Name, StringComparer.OrdinalIgnoreCase).ToDictionary(c => c.Name, c => c.Id, StringComparer.OrdinalIgnoreCase);
        var byAccount = old.DistinctBy(c => c.AccountId).ToDictionary(c => c.AccountId, c => c.Id);
        var barcodes = old.Where(c => c.Barcode.Length > 0).DistinctBy(c => c.Barcode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(c => c.Barcode, c => c.Id, StringComparer.OrdinalIgnoreCase);
        if (r.ParentAccountId is { } given && given != Guid.Empty && tree.Find(given) is null)
            throw RepositoryExtensions.NotFound<Account>();

        var steps = new List<ImportStep>();
        var created = new Dictionary<Guid, Guid>();   // المعرّف المؤقت لحساب سيُنشأ، ثم معرّفه
        Guid Real(Guid key) => created.GetValueOrDefault(key, key);

        // حسابات أول الملف: رمز واسم ورمز الحساب الرئيسي
        foreach (var head in table.Heads)
            if (head.Length >= 2 && head[0].Length > 0 && head[1].Length > 0 && tree.Find(head[0]) is null)
                AddAccount(0, head[0], head[1], tree.Find(head.ElementAtOrDefault(2) ?? "")?.Id ?? Guid.Empty);

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in table.Lines)
        {
            var name = table.Text(line, ImportColumn.Name)!;
            var code = table.Text(line, ImportColumn.AccountCode) ?? "";
            if (failed.TryGetValue(line.Number, out var failure))
            {
                steps.Add(ImportStep.Fail(line.Number, code, name, failure));
                continue;
            }
            try
            {
                steps.AddRange(Study(line, name, code));
            }
            catch (DomainException e)
            {
                steps.Add(ImportStep.Fail(line.Number, code, name, e.Message));
            }
        }
        return steps;

        IEnumerable<ImportStep> Study(ImportLine line, string name, string code)
        {
            if (name.Length == 0)
                return [ImportStep.Ignore(line.Number, code, name, Messages.ImportNameEmpty)];
            Guid? sameName = byName.TryGetValue(name, out var found) ? found : null;
            Guid? sameAccount = r.UpdateSameAccount && tree.Find(code) is { } linked && byAccount.TryGetValue(linked.Id, out var owner) ? owner : null;
            var target = r.UpdateSameAccount ? sameAccount : r.UpdateSameName ? sameName : null;
            if (!seen.Add(name) || (sameName is not null && sameName != target))
                return [ImportStep.Ignore(line.Number, code, name, Messages.ImportNameRepeated)];
            var barcode = table.Text(line, ImportColumn.Barcode);
            if (!string.IsNullOrEmpty(barcode) && barcodes.TryGetValue(barcode, out var holder) && holder != target)
                return [ImportStep.Ignore(line.Number, code, name, Messages.ImportBarcodeRepeated)];

            var request = Request(table, line, r) with { Name = name };
            if (target is { } customerId)
            {
                if (!string.IsNullOrEmpty(barcode))
                    barcodes[barcode] = customerId;
                return [new ImportStep(line.Number, code, name, ImportAction.Modify, "", async () =>
                {
                    await customerService.ChangeAsync(customerId, request, ct);
                    return customerId;
                })];
            }
            if (r.Accounts == CustomerImportAccounts.CodeInFile && code.Length == 0)
                return [ImportStep.Ignore(line.Number, code, name, Messages.ImportAccountEmpty)];
            if (!string.IsNullOrEmpty(barcode))
                barcodes[barcode] = Guid.NewGuid();
            return Add(line, name, code, request);
        }

        IEnumerable<ImportStep> Add(ImportLine line, string name, string code, CustomerRequest request)
        {
            if (r.Accounts == CustomerImportAccounts.CodeInFile && tree.Find(code) is { } existing)
                return [Step(existing.Id, code, "")];

            var (parent, note) = ParentOf(line, code);
            if (parent is { HasMovements: true } usedParent)
                (parent, note) = (null, string.Format(Messages.ImportParentUsed, usedParent.Code));
            if (r.Accounts == CustomerImportAccounts.UnderParent || code.Length == 0)
                code = tree.NextCode(parent, r.Accounts == CustomerImportAccounts.UnderParent ? 3 : 2);
            else if (tree.Find(code) is not null)
                return [ImportStep.Ignore(line.Number, code, name, Messages.ImportCodeExists)];

            var (debit, credit) = (table.Number(line, ImportColumn.BudgetDebit) ?? 0, table.Number(line, ImportColumn.BudgetCredit) ?? 0);
            var key = AddAccount(line.Number, code, name, parent?.Id ?? Guid.Empty, new AccountRequest
            {
                LatinName = request.LatinName,
                CurrencyId = currencyOf.TryGetValue(table.Text(line, ImportColumn.CurrencyCode) ?? "", out var currencyId) ? currencyId : null,
                FinalAccountId = tree.Find(table.Text(line, ImportColumn.FinalAccountCode) ?? "") is { Type: AccountType.Final } final ? final.Id : null,
                BalanceLimitSide = debit == credit ? null : debit > credit ? BalanceLimitSide.Debit : BalanceLimitSide.Credit,
                BalanceLimit = debit == credit ? null : Math.Abs(debit - credit)
            });
            return [Step(key, code, note)];

            ImportStep Step(Guid accountId, string accountCode, string text) => new(line.Number, accountCode, name, ImportAction.Add, text,
                () => customerService.AddAsync(request with { AccountId = Real(accountId) }, ct));
        }

        (Known? Parent, string Note) ParentOf(ImportLine line, string code)
        {
            if (r.Accounts == CustomerImportAccounts.UnderParent)
                return (tree.Find(r.ParentAccountId!.Value), "");
            if (r.Accounts == CustomerImportAccounts.CodeInFile)
            {
                var from = r.ParentCodeStart - 1;
                var parentCode = from >= code.Length ? "" : code.Substring(from, Math.Min(r.ParentCodeLength, code.Length - from));
                if (parentCode.Length == 0 || parentCode.Equals(code, StringComparison.OrdinalIgnoreCase))
                    return (null, "");
                return (tree.Find(parentCode) ?? tree.Find(AddAccount(line.Number, parentCode, parentCode, Guid.Empty)), "");
            }
            var (givenCode, givenName) = (table.Text(line, ImportColumn.ParentCode) ?? "", table.Text(line, ImportColumn.ParentName) ?? "");
            if (givenCode.Length == 0 && givenName.Length == 0)
                return (r.ParentAccountId is { } top ? tree.Find(top) : null, "");
            if ((givenCode.Length > 0 ? tree.Find(givenCode) : tree.FindByName(givenName)) is { } parent)
                return (parent, "");
            var above = r.ParentAccountId is { } aboveId ? tree.Find(aboveId) : null;
            var newCode = givenCode.Length > 0 ? givenCode : tree.NextCode(above, 2);
            return (tree.Find(AddAccount(line.Number, newCode, givenName.Length > 0 ? givenName : newCode, above is { HasMovements: false } ? above.Id : Guid.Empty)), "");
        }

        Guid AddAccount(int line, string code, string name, Guid parentId, AccountRequest? details = null)
        {
            var key = Guid.NewGuid();
            tree.Add(new Known(key, code, name, parentId, AccountType.Normal, false));
            steps.Add(new ImportStep(line, code, name, ImportAction.Add, "", async () =>
            {
                // الختامي المذكور، وإلا فختامي الحساب الرئيسي، وإلا فأول حساب ختامي
                var id = await accountService.AddAsync((details ?? new AccountRequest()) with
                {
                    Code = code, Name = name, ParentId = parentId == Guid.Empty ? null : Real(parentId),
                    FinalAccountId = details?.FinalAccountId ?? (parentId == Guid.Empty ? finalId : null)
                }, ct);
                await unitOfWork.SaveChangesAsync(ct);
                return created[key] = id;
            }, IsListed: false));
            return key;
        }
    }

    private static CustomerRequest Request(ImportTable t, ImportLine line, CustomerImportRequest r)
    {
        string? Of(ImportColumn column) => t.Text(line, column);
        return new CustomerRequest
        {
            LatinName = Of(ImportColumn.LatinName), Prefix = Of(ImportColumn.Prefix), Suffix = Of(ImportColumn.Suffix), Nationality = Of(ImportColumn.Nationality),
            Phone = Of(ImportColumn.Phone), Phone2 = Of(ImportColumn.Phone2), Fax = Of(ImportColumn.Fax), Telex = Of(ImportColumn.Telex), Mobile = Of(ImportColumn.Mobile),
            Pager = Of(ImportColumn.Pager), Email = Of(ImportColumn.Email), HomePage = Of(ImportColumn.HomePage), Notes = Of(ImportColumn.Notes),
            DiscountRatio = t.Number(line, ImportColumn.DiscountRatio), DefaultPrice = PriceOf(Of(ImportColumn.DefaultPrice)), Gender = Of(ImportColumn.Gender),
            Certificate = Of(ImportColumn.Certificate), Job = Of(ImportColumn.Job), JobCategory = Of(ImportColumn.JobCategory),
            DateOfBirth = t.Date(line, ImportColumn.DateOfBirth), Barcode = Of(ImportColumn.Barcode), UserField1 = Of(ImportColumn.UserField1),
            UserField2 = Of(ImportColumn.UserField2), UserField3 = Of(ImportColumn.UserField3), UserField4 = Of(ImportColumn.UserField4),
            IsHidden = t.Number(line, ImportColumn.IsHidden) is { } hidden ? hidden != 0 : null, Head = Of(ImportColumn.Head), Country = Of(ImportColumn.Country),
            City = Of(ImportColumn.City), Area = Of(ImportColumn.Area), Street = Of(ImportColumn.Street), Address = Of(ImportColumn.Address),
            PostBox = Of(ImportColumn.PostBox), ZipCode = Of(ImportColumn.ZipCode), CustomFields = ImportFields.Of(line, r.CustomFields)
        };
    }

    /// <summary>اسم السعر إلى رقمه في بطاقة الزبون. غير المعروف سعر المستهلك.</summary>
    private static int? PriceOf(string? text) => text is null ? null : ImportTable.Choice<MaterialPriceType>(text) switch
    {
        MaterialPriceType.Whole => 0,
        MaterialPriceType.Half => 1,
        MaterialPriceType.Export => 2,
        MaterialPriceType.Vendor => 3,
        MaterialPriceType.Retail => 4,
        _ => 5
    };

    /// <summary>الحسابات الموجودة وما سيُنشأ منها.</summary>
    private sealed class AccountBook
    {
        private readonly Dictionary<Guid, Known> _byId = [];
        private readonly Dictionary<string, Known> _byCode = new(StringComparer.OrdinalIgnoreCase);

        public AccountBook(IEnumerable<Known> all)
        {
            foreach (var account in all)
                Add(account);
        }

        public void Add(Known account)
        {
            _byId[account.Id] = account;
            _byCode.TryAdd(account.Code, account);
        }

        public Known? Find(Guid id) => _byId.GetValueOrDefault(id);
        public Known? Find(string code) => code.Length == 0 ? null : _byCode.GetValueOrDefault(code);
        public Known? FindByName(string name) => _byId.Values.FirstOrDefault(a => a.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        /// <summary>رمز الحساب الرئيسي ثم رقم متسلسل بعد أكبر رقم تحته.</summary>
        public string NextCode(Known? parent, int digits)
        {
            var (parentId, prefix) = (parent?.Id ?? Guid.Empty, parent?.Code ?? "");
            var last = _byId.Values.Where(a => a.ParentId == parentId && a.Code.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                .Select(a => long.TryParse(a.Code[prefix.Length..], out var number) ? number : 0).DefaultIfEmpty().Max();
            string code;
            do
                code = prefix + (++last).ToString($"D{digits}");
            while (_byCode.ContainsKey(code));
            return code;
        }
    }
}

internal static class ImportFields
{
    /// <summary>الحقول الإضافية من أعمدتها.</summary>
    public static IReadOnlyList<CustomFieldInput>? Of(ImportLine line, IReadOnlyList<ImportCustomField>? fields)
    {
        if (fields is null or { Count: 0 })
            return null;
        if (fields.Any(f => f.Column < 1))
            throw new DomainException("ImportCustomField", Messages.ImportCustomFieldInvalid);
        return [.. fields.Select(f => new CustomFieldInput { FieldId = f.FieldId, Value = ImportTable.CellOf(line, f.Column - 1) })];
    }
}
