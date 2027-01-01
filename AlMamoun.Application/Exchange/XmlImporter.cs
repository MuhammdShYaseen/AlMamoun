using System.Xml.Linq;
using AlMamoun.Application.Accounts;
using AlMamoun.Application.Bills;
using AlMamoun.Application.Cheques;
using AlMamoun.Application.Closing;
using AlMamoun.Application.CostCenters;
using AlMamoun.Application.Currencies;
using AlMamoun.Application.Customers;
using AlMamoun.Application.Import;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Application.Materials;
using AlMamoun.Application.Stores;
using AlMamoun.Application.Vouchers;
using AlMamoun.Contracts.DTOs.Accounts;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.DTOs.Cheques;
using AlMamoun.Contracts.DTOs.CostCenters;
using AlMamoun.Contracts.DTOs.Currencies;
using AlMamoun.Contracts.DTOs.Customers;
using AlMamoun.Contracts.DTOs.Exchange;
using AlMamoun.Contracts.DTOs.JournalEntries;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Contracts.DTOs.Stores;
using AlMamoun.Contracts.DTOs.Vouchers;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Branches;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Exchange;

/// <summary>ما يحتاجه الاستيراد من قراءة وخدمات.</summary>
public sealed record XmlImportServices(
    IRepository<Bill> Bills,
    IRepository<PaymentVoucher> Vouchers,
    IRepository<Cheque> Cheques,
    IRepository<JournalEntry> Entries,
    IRepository<BillType> BillTypes,
    IRepository<JournalEntryType> VoucherTypes,
    IRepository<ChequeType> ChequeTypes,
    IRepository<Account> Accounts,
    IRepository<Customer> Customers,
    IRepository<MaterialGroup> Groups,
    IRepository<Store> Stores,
    IRepository<CostCenter> CostCenters,
    IRepository<Material> Materials,
    IRepository<Currency> Currencies,
    IRepository<Branch> Branches,
    IRepository<Option> Options,
    CurrencyService CurrencyService,
    AccountService AccountService,
    CustomerService CustomerService,
    MaterialGroupService GroupService,
    StoreService StoreService,
    CostCenterService CenterService,
    MaterialService MaterialService,
    BillService BillService,
    ChequeService ChequeService,
    VoucherService VoucherService,
    JournalEntryService EntryService,
    DocumentLock DocumentLock,
    BranchAccess BranchAccess);

/// <summary>
/// يقرأ ملف XML ويضيف ما فيه بخدمات البطاقات والمستندات نفسها. البطاقة تُعرف بمعرّفها ثم برمزها (الزبون باسمه)، أو برمزها وحده.
/// الجديد يبقى بمعرّفه، فيُعرف عند الاستيراد ثانية. المصدر: rep_ImportMat و repImpPostGenBill والوثائق الرسمية.
/// </summary>
public sealed class XmlImporter(XmlImportServices s, ImportRunner runner)
{
    /// <summary>هوية آخر ملف استُورد. خيار خاص بالمأمون: اسمه في الأصل غير معروف.</summary>
    private const string LastFile = "AlMamoun_LastXmlFile";

    // ── ما في الملف ──────────────────────────────────────────────────────────

    internal async Task<XmlFileInfo> InspectAsync(Stream file, CancellationToken ct)
    {
        var x = await XmlText.LoadAsync(file, ct);
        (ExchangeKind Kind, int Count)[] counts =
        [
            (ExchangeKind.Currency, x.Elements("Currency").Elements("cr").Count()), (ExchangeKind.Account, x.Elements("Accounts").Elements("A").Count()),
            (ExchangeKind.Customer, x.Elements("Customers").Elements("Cu").Count()), (ExchangeKind.MaterialGroup, x.Elements("Groups").Elements("G").Count()),
            (ExchangeKind.Store, x.Elements("Stores").Elements("S").Count()), (ExchangeKind.CostCenter, x.Elements("Cost1").Elements("Q").Count()),
            (ExchangeKind.Material, x.Elements("Materials").Elements("M").Count()), (ExchangeKind.Bill, x.Elements("Bill").Count()),
            (ExchangeKind.Cheque, x.Descendants("H").Count()), (ExchangeKind.Voucher, x.Elements("Pay").Elements("P").Count()), (ExchangeKind.JournalEntry, x.Elements("CEntry").Elements("W").Count())
        ];
        var id = x.Element("ExportVersion")!.Id("Id");
        return new XmlFileInfo(x.Element("ExportVersion")!.Text("V"), id, await WasImportedAsync(id, ct),
            [.. counts.Where(c => c.Count > 0).Select(c => new XmlKindCount(c.Kind, c.Kind.ToText(), c.Count))],
            [.. (await TypesAsync(x, [], ct)).Select(t => new XmlFileType(t.Kind, t.FileId, t.Name, t.Match?.Id, t.Match?.Name ?? ""))]);
    }

    private async Task<bool> WasImportedAsync(Guid fileId, CancellationToken ct) =>
        fileId != Guid.Empty && await s.Options.GetGuidAsync(LastFile, ct) == fileId;

    private sealed record TypeCard(Guid Id, string Name, string LatinName, BillKind? Kind);
    private sealed record FileType(ExchangeKind Kind, Guid FileId, string Name, TypeCard? Match);

    /// <summary>النمط المختار، ثم الذي بالمعرّف نفسه، ثم الذي بالاسم نفسه ونوع الفاتورة نفسه.</summary>
    private async Task<List<FileType>> TypesAsync(XElement x, IReadOnlyList<XmlTypeMap> chosen, CancellationToken ct)
    {
        var ofBills = (await s.BillTypes.Query().AsNoTracking().OrderBy(t => t.SortNumber).ToListAsync(ct)).Where(t => t is { IsOrder: false, IsPaired: false })
            .Select(t => new TypeCard(t.Id, t.Name, t.LatinName, t.Kind)).ToList();
        var ofVouchers = (await s.VoucherTypes.Query().AsNoTracking().OrderBy(t => t.SortNumber).ToListAsync(ct)).ConvertAll(t => new TypeCard(t.Id, t.Name, t.LatinName, null));
        var ofCheques = (await s.ChequeTypes.Query().AsNoTracking().OrderBy(t => t.SortNumber).ToListAsync(ct)).ConvertAll(t => new TypeCard(t.Id, t.Name, t.LatinName, null));
        return [.. Find(ExchangeKind.BillType, x.Elements("BillsTypes").Elements("D"), ofBills), .. Find(ExchangeKind.VoucherType, x.Elements("PayDesc").Elements("Y"), ofVouchers),
            .. Find(ExchangeKind.ChequeType, x.Elements("ChkDesc").Elements("K"), ofCheques)];

        // الأصل قد يكتب النمط نفسه مرتين
        IEnumerable<FileType> Find(ExchangeKind kind, IEnumerable<XElement> found, List<TypeCard> cards) => found.DistinctBy(t => t.Id("Type")).Select(t =>
        {
            var (id, names) = (t.Id("Type"), new[] { t.Text("Name"), t.Text("LatinName") }.Where(n => n.Length > 0).ToHashSet(StringComparer.OrdinalIgnoreCase));
            var wanted = chosen.FirstOrDefault(c => c.FileTypeId == id)?.TypeId;
            var match = wanted is { } typeId ? cards.Find(c => c.Id == typeId) ?? throw RepositoryExtensions.NotFound<BillType>()
                : cards.Find(c => c.Id == id) ?? cards.Find(c => (names.Contains(c.Name) || names.Contains(c.LatinName)) && (c.Kind is null || (int)c.Kind == t.Int("iType")));
            return new FileType(kind, id, t.Text("Name"), match);
        });
    }

    // ── الاستيراد ────────────────────────────────────────────────────────────

    internal async Task<XmlImportReport> ImportAsync(Stream file, XmlImportRequest r, CancellationToken ct)
    {
        if ((r.UpdateBills && r.RepeatBills) || (r.UpdateVouchers && r.RepeatVouchers))
            throw new DomainException("XmlOptions", Messages.XmlUpdateOrRepeat);
        var x = await XmlText.LoadAsync(file, ct);
        var fileId = x.Element("ExportVersion")!.Id("Id");
        if (!r.AllowSameFile && await WasImportedAsync(fileId, ct))
            throw new DomainException("XmlRepeated", Messages.XmlAlreadyImported);
        var types = await TypesAsync(x, r.Types ?? [], ct);
        var missing = types.Where(t => t.Match is null && !(r.SkipVouchers && t.Kind == ExchangeKind.VoucherType)).Select(t => $"{t.Kind.ToText()}: {t.Name}").ToList();
        if (missing.Count > 0)
            throw new DomainException("XmlTypes", Messages.XmlTypesMissing, string.Join("، ", missing));
        if (r.BranchId is { } branchId && branchId != Guid.Empty)
            await s.Branches.GetRequiredAsync(branchId, ct);
        if (r.CostCenterId is { } centerId && centerId != Guid.Empty)
            await s.CostCenters.GetRequiredAsync(centerId, ct);

        var (steps, ids) = await runner.RunStepsAsync(_ => new Study(s, x, r, types.Where(t => t.Match is not null).ToDictionary(t => t.FileId, t => t.Match!.Id), ct).RunAsync(), r.Preview,
            skipFailed: false, (step, reason) => $"{step.Kind.ToText()} {step.Code} {step.Name}: {reason}", () => RememberAsync(fileId, ct), ct);
        var rows = steps.FindAll(s => s.IsListed);
        int Count(ImportAction action) => rows.Count(s => s.Action == action);
        return new XmlImportReport(fileId, Count(ImportAction.Add), Count(ImportAction.Modify), Count(ImportAction.Ignore) + Count(ImportAction.Failed),
            [.. rows.Select(s => new XmlImportRow(s.Kind, s.Kind.ToText(), s.Code, s.Name, s.Action, s.Action.ToText(), s.Note, ids.TryGetValue(s, out var id) ? id : null))]);
    }

    private async Task RememberAsync(Guid fileId, CancellationToken ct)
    {
        if (await s.Options.OfFile().FirstOrDefaultAsync(o => o.Name == LastFile, ct) is { } option)
            option.Update(value: fileId.ToString(), time: DateTime.Now);
        else
            await s.Options.AddAsync(Option.Create(LastFile, fileId.ToString(), OptionScope.File, Guid.Empty, "", Guid.Empty, DateTime.Now), ct);
    }

    /// <summary>دراسة الملف: لكل سجل ماذا سيُفعل به. المعرّفات في الملف تُترجم إلى معرّفات هذا الملف.</summary>
    private sealed class Study(XmlImportServices s, XElement x, XmlImportRequest r, Dictionary<Guid, Guid> typeOf, CancellationToken ct)
    {
        private readonly List<ImportStep> _steps = [];
        /// <summary>معرّف البطاقة في الملف إلى معرّفها هنا. ما ليس فيه غير معروف.</summary>
        private readonly Dictionary<Guid, Guid> _ids = [];
        private readonly Dictionary<Guid, Material> _cards = [];
        private Guid _baseCurrencyId;

        private sealed record Known(Guid Id, string Code, string Name);

        private Guid? MapOrNull(Guid id) => id == Guid.Empty ? null : _ids.TryGetValue(id, out var found) ? found : null;

        /// <summary>مرجع في مستند: إذا كانت بطاقته غير معروفة فلا يُستورد المستند.</summary>
        private Guid? Map(Guid id, ExchangeKind kind) =>
            id == Guid.Empty ? null : _ids.TryGetValue(id, out var found) ? found : throw new DomainException("XmlReference", Messages.XmlReferenceMissing, kind.ToText());

        private Guid? CenterOf(Guid id) => r.CostCenterId is { } all && all != Guid.Empty ? all : Map(id, ExchangeKind.CostCenter);

        private void Add(ExchangeKind kind, string code, string name, ImportAction action, string note, Func<Task<Guid>>? run) =>
            _steps.Add(new ImportStep(_steps.Count + 1, code, name, action, note, run, Kind: kind));

        public async Task<List<ImportStep>> RunAsync()
        {
            await CurrenciesAsync();
            await AccountsAsync();
            await GroupsAsync();
            await StoresAsync();
            await CentersAsync();
            await MaterialsAsync();
            await CustomersAsync();
            await BillsAsync();
            await ChequesAsync(x.Elements("Checks").Elements("H"), null);
            if (!r.SkipVouchers)
                await VouchersAsync();
            if (!r.SkipEntries)
                await EntriesAsync();
            return [.. _steps.OrderBy(step => step.Kind < ExchangeKind.Bill ? 0 : 1)];
        }

        /// <summary>بطاقة بمعرّفها ثم برمزها، أو برمزها وحده.</summary>
        private sealed class Cards(List<Known> all, bool byCode)
        {
            private readonly Dictionary<Guid, Known> _byId = all.ToDictionary(c => c.Id);
            private readonly Dictionary<string, Known> _byCode = all.Where(c => c.Code.Length > 0).DistinctBy(c => c.Code, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(c => c.Code, StringComparer.OrdinalIgnoreCase);

            public Known? Find(Guid id, string code) => (byCode ? null : _byId.GetValueOrDefault(id)) ?? _byCode.GetValueOrDefault(code);

            /// <summary>المعرّف الذي تأخذه البطاقة الجديدة: معرّفها، أو غيره إذا كان مستعملاً لبطاقة أخرى.</summary>
            public Guid Take(Guid id, string code)
            {
                if (id == Guid.Empty || _byId.ContainsKey(id))
                    id = Guid.NewGuid();
                var card = new Known(id, code, "");
                _byId[id] = card;
                _byCode.TryAdd(code, card);
                return id;
            }
        }

        /// <summary>الأب قبل ابنه مهما كان ترتيبهما في الملف.</summary>
        private static List<XElement> InOrder(IEnumerable<XElement> found, string id, string parent)
        {
            var all = found.DistinctBy(e => e.Id(id)).ToList();
            var byId = all.ToDictionary(e => e.Id(id));
            var (done, result) = (new HashSet<XElement>(), new List<XElement>());
            foreach (var element in all)
            {
                var path = new Stack<XElement>();
                for (var e = element; e is not null && done.Add(e); e = byId.GetValueOrDefault(e.Id(parent)))
                    path.Push(e);
                result.AddRange(path);
            }
            return result;
        }

        /// <param name="update">null إذا لم يُطلب تعديل الموجود.</param>
        private void Card(ExchangeKind kind, Cards cards, Guid fileId, string code, string name, Func<Guid, Task> add, Func<Guid, Task>? update)
        {
            if (code.Length == 0)
            {
                Add(kind, code, name, ImportAction.Ignore, Messages.ImportCodeEmpty, null);
                return;
            }
            if (cards.Find(fileId, code) is { } old)
            {
                _ids[fileId] = old.Id;
                if (update is null)
                    Add(kind, code, name, ImportAction.Ignore, old.Id == fileId ? Messages.XmlIdExists : Messages.ImportCodeExists, null);
                else
                    Add(kind, code, name, ImportAction.Modify, "", async () =>
                    {
                        await update(old.Id);
                        return old.Id;
                    });
                return;
            }
            var id = _ids[fileId] = cards.Take(fileId, code);
            Add(kind, code, name, ImportAction.Add, "", async () =>
            {
                await add(id);
                return id;
            });
        }

        // ── البطاقات ─────────────────────────────────────────────────────────

        private async Task CurrenciesAsync()
        {
            var old = await s.Currencies.Query().AsNoTracking().OrderBy(c => c.Number).ToListAsync(ct);
            _baseCurrencyId = old.Find(c => c.Rate == 1)?.Id ?? throw new DomainException("NotFound", Messages.DefaultCurrencyMissing);
            var cards = new Cards(old.ConvertAll(c => new Known(c.Id, c.Code, c.Name)), r.MatchByCode);
            foreach (var c in x.Elements("Currency").Elements("cr").DistinctBy(c => c.Id("CurGuid")))
            {
                // العملة الأساسية واحدة: مبالغ الملف كلها بها
                if (c.Number("CurVal") == 1 && cards.Find(c.Id("CurGuid"), c.Text("CurCode")) is var same && same?.Id != _baseCurrencyId && !old.Exists(o => o.Id == same?.Id && o.Rate == 1))
                    throw new DomainException("XmlCurrency", Messages.XmlBaseCurrencyDiffers, c.Text("CurName"));
                Card(ExchangeKind.Currency, cards, c.Id("CurGuid"), c.Text("CurCode"), c.Text("CurName"), id => s.CurrencyService.AddAsync(new CurrencyRequest
                {
                    Code = c.Text("CurCode"), Name = c.Text("CurName"), LatinName = c.Text("CurLatinName"), Rate = c.Number("CurVal"), PartName = c.Text("CurPartName"),
                    LatinPartName = c.Text("CurLatinPartName"), PartPrecision = c.Int("CurPartPrecision"), Security = SecurityOf(c, "CurSecurity")
                }, ct, id), null);
            }
        }

        private static int SecurityOf(XElement e, string name) => Math.Clamp(e.Int(name), 1, 3);

        private async Task AccountsAsync()
        {
            var old = await s.Accounts.Query().AsNoTracking().OrderBy(a => a.Number).Select(a => new Known(a.Id, a.Code, a.Name)).ToListAsync(ct);
            var used = (await s.Entries.Query().SelectMany(e => e.Lines).Select(l => l.AccountId).Distinct().ToListAsync(ct)).ToHashSet();
            var cards = new Cards(old, r.MatchByCode);
            var all = x.Elements("Accounts").Elements("A").ToList();
            // الختامي أولاً، لأن العادي يصب فيه
            foreach (var a in InOrder(all.Where(a => a.Int("AccType") == (int)AccountType.Final), "AccPtr", "AccParentGuid")
                .Concat(InOrder(all.Where(a => a.Int("AccType") != (int)AccountType.Final), "AccPtr", "AccParentGuid")))
            {
                var (code, name, type) = (a.Text("AccCode"), a.Text("AccName"), (AccountType)a.Int("AccType"));
                // فروع الحساب التجميعي والتوزيعي ليست في الملف
                if (type is not (AccountType.Normal or AccountType.Final) && cards.Find(a.Id("AccPtr"), code) is null)
                {
                    Add(ExchangeKind.Account, code, name, ImportAction.Ignore, Messages.XmlCompositeIgnored, null);
                    continue;
                }
                var request = new AccountRequest
                {
                    Name = name, LatinName = a.TextOrNull("AccLatinName"), Notes = a.TextOrNull("Note"), Security = SecurityOf(a, "AccSecurity"),
                    BalanceLimit = a.NumberOrNull("MaxDebit"), BalanceLimitSide = a.Int("AccWarn") is var side && Enum.IsDefined((BalanceLimitSide)side) ? (BalanceLimitSide)side : null
                };
                var (currencyId, rate) = (MapOrNull(a.Id("AccCurGuid")), a.Number("AccCurVal"));
                var (parentId, finalId) = (MapOrNull(a.Id("AccParentGuid")), MapOrNull(a.Id("AccFinalGuid")));
                if (parentId is { } parent && used.Contains(parent))
                    parentId = null;
                Card(ExchangeKind.Account, cards, a.Id("AccPtr"), code, name,
                    id => s.AccountService.AddAsync(request with { Code = code, Type = type, ParentId = parentId, FinalAccountId = finalId, CurrencyId = currencyId, CurrencyRate = rate > 0 ? rate : null }, ct, id),
                    r.UpdateAccounts ? id => s.AccountService.ModifyAsync(id, request, ct) : null);
            }
        }

        private async Task GroupsAsync()
        {
            var cards = new Cards(await s.Groups.Query().AsNoTracking().OrderBy(g => g.Number).Select(g => new Known(g.Id, g.Code, g.Name)).ToListAsync(ct), r.MatchByCode);
            foreach (var g in InOrder(x.Elements("Groups").Elements("G"), "gPtr", "ParentGuid"))
            {
                var parentId = MapOrNull(g.Id("ParentGuid"));
                var fileId = g.Id("gPtr");
                Card(ExchangeKind.MaterialGroup, cards, fileId, g.Text("GroupCode"), g.Text("GroupName"), id => s.GroupService.AddAsync(new MaterialGroupRequest
                {
                    Code = g.Text("GroupCode"), Name = g.Text("GroupName"), LatinName = g.Text("GroupLatinName"), ParentId = parentId, Notes = g.Text("GroupNotes"), VatRatio = g.Number("GroupVat"),
                    Security = SecurityOf(g, "GroupSecurity"), Accounts = AccountsOf(fileId, MaterialAccountsOwner.MaterialGroup)
                }, ct, id), null);
            }
        }

        private async Task StoresAsync()
        {
            var cards = new Cards(await s.Stores.Query().AsNoTracking().OrderBy(c => c.Number).Select(c => new Known(c.Id, c.Code, c.Name)).ToListAsync(ct), r.MatchByCode);
            foreach (var c in InOrder(x.Elements("Stores").Elements("S"), "sptr", "StoreParentGuid"))
            {
                var (parentId, accountId) = (MapOrNull(c.Id("StoreParentGuid")), MapOrNull(c.Id("StoreAcc")));
                Card(ExchangeKind.Store, cards, c.Id("sptr"), c.Text("StoreCode"), c.Text("StoreName"), id => s.StoreService.AddAsync(new StoreRequest
                {
                    Code = c.Text("StoreCode"), Name = c.Text("StoreName"), LatinName = c.Text("StoreLatinName"), ParentId = parentId, AccountId = accountId, Address = c.Text("StoreAddress"),
                    Keeper = c.Text("StoreKeeper"), Security = SecurityOf(c, "StoreSecurity")
                }, ct, id), null);
            }
        }

        private async Task CentersAsync()
        {
            var cards = new Cards(await s.CostCenters.Query().AsNoTracking().OrderBy(c => c.Number).Select(c => new Known(c.Id, c.Code, c.Name)).ToListAsync(ct), r.MatchByCode);
            foreach (var c in InOrder(x.Elements("Cost1").Elements("Q"), "CostGuid", "CostParentGuid"))
            {
                var (code, name) = (c.Text("CostCode"), c.Text("CostName"));
                if (c.Int("CostType") != (int)CostCenterType.Normal && cards.Find(c.Id("CostGuid"), code) is null)
                {
                    Add(ExchangeKind.CostCenter, code, name, ImportAction.Ignore, Messages.XmlCompositeIgnored, null);
                    continue;
                }
                var request = new CostCenterRequest { Name = name, LatinName = c.TextOrNull("CostLatinName"), Notes = c.TextOrNull("CostNote"), Security = SecurityOf(c, "CostSecurity") };
                var parentId = MapOrNull(c.Id("CostParentGuid"));
                Card(ExchangeKind.CostCenter, cards, c.Id("CostGuid"), code, name, id => s.CenterService.AddAsync(request with { Code = code, ParentId = parentId }, ct, id),
                    r.UpdateCostCenters ? id => s.CenterService.ModifyAsync(id, request, ct) : null);
            }
        }

        /// <summary>حسابات مادة أو مجموعة في أنماط الفواتير. null إذا لم تكن في الملف.</summary>
        private List<BillTypeAccounts>? AccountsOf(Guid fileId, MaterialAccountsOwner owner)
        {
            var found = x.Elements("MatAcc").Elements("Z").Where(z => z.Id("MAObjGuid") == fileId && z.Int("MAMatAccType") == (int)owner && typeOf.ContainsKey(z.Id("MABillTypeGuid")))
                .DistinctBy(z => z.Id("MABillTypeGuid")).ToList();
            return found.Count == 0 ? null : found.ConvertAll(z =>
            {
                Guid Of(string name) => MapOrNull(z.Id(name)) ?? Guid.Empty;
                return new BillTypeAccounts
                {
                    BillTypeId = typeOf[z.Id("MABillTypeGuid")], MaterialAccountId = Of("MAMatAccGuid"), DiscountAccountId = Of("MADiscAccGuid"), ExtraAccountId = Of("MAExtraAccGuid"),
                    VatAccountId = Of("MAVATAccGuid"), CostAccountId = Of("MACostAccGuid"), StoreAccountId = Of("MAStoreAccGuid")
                };
            });
        }

        private async Task MaterialsAsync()
        {
            var old = await s.Materials.Query().AsNoTracking().ToListAsync(ct);
            var oldById = old.ToDictionary(m => m.Id);
            var cards = new Cards(old.ConvertAll(m => new Known(m.Id, m.Code, m.Name)), r.MatchByCode);
            var names = old.DistinctBy(m => m.Name, StringComparer.OrdinalIgnoreCase).ToDictionary(m => m.Name, m => m.Id, StringComparer.OrdinalIgnoreCase);
            var namesRepeat = await s.Options.IsOnAsync(OptionNames.MaterialNameCanRepeat, ct);
            foreach (var m in x.Elements("Materials").Elements("M").DistinctBy(m => m.Id("mptr")))
            {
                var (fileId, code, name) = (m.Id("mptr"), m.Text("MatCode"), m.Text("MatName"));
                var target = cards.Find(fileId, code)?.Id;
                if (target is null && !namesRepeat && names.TryGetValue(name, out var sameName))
                {
                    // الاسم لا يتكرر: المادة الموجودة بالاسم نفسه غيرها، فلا يُخمَّن أنها هي
                    Add(ExchangeKind.Material, code, name, ImportAction.Ignore, Messages.ImportNameRepeated, null);
                    continue;
                }
                var request = MaterialOf(m, fileId);
                var groupId = MapOrNull(m.Id("MatGroupGuid"));
                var full = request with { Code = code, GroupId = groupId };
                Card(ExchangeKind.Material, cards, fileId, code, name, id => s.MaterialService.AddAsync(full, ct, id), !r.UpdateMaterials ? null : id => s.MaterialService.ModifyAsync(id, r.KeepPrices
                    ? request with { Prices = null, Unit2Prices = null, Unit3Prices = null, PriceBasis = null, GroupId = groupId } : request with { GroupId = groupId }, ct));
                if (_ids.TryGetValue(fileId, out var realId))
                {
                    names.TryAdd(name, realId);
                    // للفواتير: وحدات المادة كما ستكون
                    _cards[realId] = oldById.TryGetValue(realId, out var card) ? card : UnitsOf(request with { Code = code });
                }
            }
            foreach (var card in old)
                _cards.TryAdd(card.Id, card);
        }

        private static Material UnitsOf(MaterialRequest q)
        {
            var card = new Material(q.Code!, q.Name!);
            card.SetUnits(unit1: q.Unit1, unit2: q.Unit2, unit2Factor: q.Unit2Factor, unit3: q.Unit3, unit3Factor: q.Unit3Factor, isUnit2FactorVariable: q.IsUnit2FactorVariable,
                isUnit3FactorVariable: q.IsUnit3FactorVariable);
            return card;
        }

        private MaterialRequest MaterialOf(XElement m, Guid fileId)
        {
            var (has2, has3) = (m.Text("MatUnit2").Length > 0, m.Text("MatUnit3").Length > 0);
            var rate = m.Number("MatCurrencyVal");
            MaterialPricesRequest Prices(string whole, string half, string export, string vendor, string retail, string endUser) => new()
            {
                Whole = m.Number(whole), Half = m.Number(half), Export = m.Number(export), Vendor = m.Number(vendor), Retail = m.Number(retail), EndUser = m.Number(endUser)
            };
            return new MaterialRequest
            {
                Name = m.Text("MatName"), LatinName = m.TextOrNull("MatLatinName"), Specification = m.TextOrNull("MatSpec"), Barcode = m.TextOrNull("MatBarCode"),
                Barcode2 = has2 ? m.TextOrNull("MatBarCode2") : null, Barcode3 = has3 ? m.TextOrNull("MatBarCode3") : null, Unit1 = m.TextOrNull("MatUnity"), Unit2 = m.TextOrNull("MatUnit2"),
                Unit3 = m.TextOrNull("MatUnit3"), Unit2Factor = has2 ? m.Number("MatUnit2Factor") : null, Unit3Factor = has3 ? m.Number("MatUnit3Factor") : null,
                IsUnit2FactorVariable = m.Flag("MatUnit2FactFlag"), IsUnit3FactorVariable = m.Flag("MatUnit3FactFlag"),
                DefaultUnit = m.Int("MatDefUnit") switch { 2 when has2 => MaterialUnit.Second, 3 when has3 => MaterialUnit.Third, _ => MaterialUnit.First },
                HighLimit = m.Number("MatHigh"), LowLimit = m.Number("MatLow"), OrderLimit = m.Number("MatOrder"),
                // القيم في الملف بالعملة الأساسية، كما تُخزّن
                PriceBasis = Enum.IsDefined((MaterialPriceBasis)m.Int("MatPriceType")) ? (MaterialPriceBasis)m.Int("MatPriceType") : MaterialPriceBasis.MaxPrice,
                Prices = Prices("Whole2", "half2", "Export2", "Vendor2", "retail2", "EndUser2"),
                Unit2Prices = has2 ? Prices("Whole2Unit2", "half2Unit2", "Export2Unit2", "Vendor2Unit2", "Retail2Unit2", "EndUser2Unit2") : null,
                Unit3Prices = has3 ? Prices("Whole2Unit3", "half2Unit3", "Export2Unit3", "Vendor2Unit3", "Retail2Unit3", "EndUser2Unit3") : null,
                Bonus = m.Number("MatBonus"), BonusOne = m.Number("MatBonusOne"), CurrencyId = MapOrNull(m.Id("MatCurrencyGuid")), CurrencyRate = rate > 0 && MapOrNull(m.Id("MatCurrencyGuid")) is not null ? rate : null,
                // الأصل الثابت تلزمه بطاقة أصل ليست في الملف
                Type = m.Int("MatType") == (int)MaterialType.Service ? MaterialType.Service : MaterialType.Stock, Security = SecurityOf(m, "MatSecurity"), Origin = m.Text("MatOrigin"), Company = m.Text("MatCompany"),
                Position = m.Text("MatPos"), Dimensions = m.Text("MatDim"), Color = m.Text("MatColor"), Provenance = m.Text("MatProvenance"), Quality = m.Text("MatQuality"), Model = m.Text("MatModel"),
                HasExpireDate = m.Flag("MatExpireFlag"), HasProductionDate = m.Flag("MatProdFlag"), HasSerialNumbers = m.Flag("MatSNFlag"), ForceSerialOnInput = m.Flag("MatForceInSN"),
                ForceSerialOnOutput = m.Flag("MatForceOutSN"), ForceExpireOnInput = m.Flag("MatForceInExpire"), ForceExpireOnOutput = m.Flag("MatForceOutExpire"), VatRatio = m.Number("MatVAT"),
                IsIntegerQuantity = m.Flag("MatIsIntegerQuantity"), Accounts = AccountsOf(fileId, MaterialAccountsOwner.Material)
            };
        }

        private async Task CustomersAsync()
        {
            // الزبون يُعرف باسمه لا برمز
            var cards = new Cards(await s.Customers.Query().AsNoTracking().OrderBy(c => c.Number).Select(c => new Known(c.Id, c.CustomerName, c.CustomerName)).ToListAsync(ct), r.MatchByCode);
            foreach (var c in x.Elements("Customers").Elements("Cu").DistinctBy(c => c.Id("cptr")))
            {
                var name = c.Text("CustName");
                var address = c.Element("CustAddresses")?.Element("CustAddress") ?? new XElement("CustAddress");
                var request = new CustomerRequest
                {
                    Name = name, LatinName = c.TextOrNull("CustLatinName"), Prefix = c.TextOrNull("CustPrefix"), Nationality = c.TextOrNull("CustNation"), Phone = c.TextOrNull("phone1"), Phone2 = c.TextOrNull("phone2"),
                    Fax = c.TextOrNull("Fax"), Telex = c.TextOrNull("Telex"), Notes = c.TextOrNull("Note"), Security = SecurityOf(c, "Security"), DiscountRatio = c.NumberOrNull("DiscountRatio"),
                    DefaultPrice = c.Element("DefaultPrice") is null ? null : c.Int("DefaultPrice"), Email = c.TextOrNull("CustEmail"), HomePage = c.TextOrNull("CustHomePage"), Suffix = c.TextOrNull("CustSuffix"),
                    Mobile = c.TextOrNull("CustMobile"), Pager = c.TextOrNull("CustPager"), Hobbies = c.TextOrNull("CustHoppies"), Gender = c.TextOrNull("CustGender"), Certificate = c.TextOrNull("CustCertificate"),
                    Country = address.TextOrNull("CountryName"), City = address.TextOrNull("CityName"), Area = address.TextOrNull("AreaName"), Address = address.TextOrNull("AddressName")
                };
                var accountId = MapOrNull(c.Id("AcGuid"));
                if (accountId is null && cards.Find(c.Id("cptr"), name) is null)
                {
                    Add(ExchangeKind.Customer, "", name, ImportAction.Ignore, string.Format(Messages.XmlReferenceMissing, ExchangeKind.Account.ToText()), null);
                    continue;
                }
                Card(ExchangeKind.Customer, cards, c.Id("cptr"), name, name, id => s.CustomerService.AddAsync(request with { AccountId = accountId }, ct, id),
                    r.UpdateCustomers ? id => s.CustomerService.ChangeAsync(id, request, ct) : null);
            }
        }

        // ── المستندات ────────────────────────────────────────────────────────

        private HashSet<Guid>? _branchIds;

        /// <summary>فرع المستند كما ستحفظه خدمته، لأن الرقم لا يتكرر داخل الفرع.</summary>
        private async Task<Guid> BranchOfAsync(Guid fileId, Guid fallback)
        {
            _branchIds ??= (await s.Branches.Query().Select(b => b.Id).ToListAsync(ct)).ToHashSet();
            Guid? requested = r.BranchId is { } chosen && chosen != Guid.Empty ? chosen : _branchIds.Contains(fileId) ? fileId : null;
            return await s.BranchAccess.ResolveAsync(requested, fallback, ct);
        }

        private async Task<string?> DateReasonAsync(DateTime date)
        {
            var (start, end) = (await s.Options.GetDateAsync(OptionNames.PeriodStart, ct), await s.Options.GetDateAsync(OptionNames.PeriodEnd, ct));
            return (start is { } first && date < first.Date) || (end is { } last && date > last.Date) ? Messages.ImportBillDateOutside : null;
        }

        /// <summary>مستند موجود أو رقمه مستعمل: يُعدَّل أو يُتجاهل أو يُضاف برقم جديد.</summary>
        /// <returns>null إذا تُجوهل.</returns>
        private (bool IsNew, Guid Id, int? Number)? Decide(
            ExchangeKind kind, Guid fileId, int number, string name, bool exists, bool numberIsUsed, bool update, bool repeat)
        {
            if (exists && update)
                return (false, fileId, number);
            if (repeat && (exists || numberIsUsed))
                return (true, exists ? Guid.NewGuid() : fileId, null);
            if (!exists && !numberIsUsed)
                return (true, fileId, number > 0 ? number : null);
            Add(kind, number.ToString(), name, ImportAction.Ignore, exists ? Messages.XmlIdExists : Messages.XmlNumberExists, null);
            return null;
        }

        private async Task BillsAsync()
        {
            var found = x.Elements("Bill").Where(b => b.Element("B") is not null).OrderBy(b => b.Element("B")!.Date("BillDate")).ThenBy(b => b.Element("B")!.Int("BillNumber")).ToList();
            var fileIds = found.ConvertAll(b => b.Element("B")!.Id("BillGuid"));
            var existing = (await s.Bills.Query().Where(b => fileIds.Contains(b.Id)).Select(b => new { b.Id, b.BillTypeId }).ToListAsync(ct)).ToDictionary(b => b.Id, b => b.BillTypeId);
            var typeIds = typeOf.Values.ToList();
            var numbers = (await s.Bills.Query().Where(b => typeIds.Contains(b.BillTypeId)).Select(b => new { b.BillTypeId, b.BranchId, b.Number }).ToListAsync(ct))
                .Select(b => (b.BillTypeId, b.BranchId, b.Number)).ToHashSet();
            var types = await s.BillTypes.Query().AsNoTracking().Where(t => typeIds.Contains(t.Id)).ToDictionaryAsync(t => t.Id, ct);
            foreach (var bill in found)
            {
                var b = bill.Element("B")!;
                var (fileId, number, name, date) = (b.Id("BillGuid"), b.Int("BillNumber"), b.Text("BillCustName"), b.Date("BillDate"));
                try
                {
                    if (!typeOf.TryGetValue(b.Id("BillTypeGuid"), out var typeId) || !types.TryGetValue(typeId, out var type))
                        throw new DomainException("XmlReference", Messages.XmlReferenceMissing, ExchangeKind.BillType.ToText());
                    if (await DateReasonAsync(date) is { } reason)
                        throw new DomainException("Period", reason);
                    await s.DocumentLock.EnsureOpenAsync(date, type, ct);
                    var branchId = await BranchOfAsync(b.Id("BillBranch"), type.DefaultBranchId);
                    var exists = existing.TryGetValue(fileId, out var oldType);
                    var numberIsUsed = numbers.Contains((typeId, branchId, number));
                    if (Decide(ExchangeKind.Bill, fileId, number, name, exists, numberIsUsed, r.UpdateBills && oldType == typeId, r.RepeatBills) is not var (isNew, id, newNumber))
                        continue;
                    var request = BillOf(bill, b, type, branchId, date);
                    string?[] fields = [b.TextOrNull("BillFld1"), b.TextOrNull("BillFld2"), b.TextOrNull("BillFld3"), b.TextOrNull("BillFld4")];
                    numbers.Add((typeId, branchId, newNumber ?? -1));
                    Add(ExchangeKind.Bill, number.ToString(), name, isNew ? ImportAction.Add : ImportAction.Modify, isNew && newNumber is null ? Messages.XmlRenumbered : "", async () =>
                    {
                        var billType = await s.BillTypes.GetRequiredAsync(typeId, ct);
                        if (isNew)
                        {
                            var added = await s.BillService.AddAsync(billType, request, newNumber, ct, id: id);
                            added.Update(textField1: fields[0], textField2: fields[1], textField3: fields[2], textField4: fields[3]);
                            await s.BillService.CompleteAsync(added, billType, ct, r.PostBills, r.GenerateEntries);
                            return id;
                        }
                        var old = await s.Bills.GetRequiredAsync(id, ct);
                        await s.BillService.EnsureStandaloneAsync(id, ct);
                        var state = await s.BillService.ClearAsync(old, billType, ct);
                        await s.BillService.RefillAsync(old, billType, request, old.BranchId, null, ct);
                        old.Update(textField1: fields[0], textField2: fields[1], textField3: fields[2], textField4: fields[3]);
                        await s.BillService.RestoreAsync(old, billType, state, ct);
                        return id;
                    });
                    await ChequesAsync(bill.Elements("Checks").Elements("BillCheck").Elements("H"), id);
                }
                catch (DomainException e)
                {
                    Add(ExchangeKind.Bill, number.ToString(), name, ImportAction.Ignore, e.Message, null);
                }
            }
        }

        private BillRequest BillOf(XElement bill, XElement b, BillType type, Guid? branchId, DateTime date)
        {
            var rate = b.Number("BillCurrencyVal") is var given && given > 0 ? given : 1;
            var items = bill.Elements("Items").Elements("I").Select(i =>
            {
                var materialId = Map(i.Id("MatPtr"), ExchangeKind.Material) ?? throw new DomainException("XmlReference", Messages.XmlReferenceMissing, ExchangeKind.Material.ToText());
                var card = _cards[materialId];
                var (quantity, price, other) = (i.Numbers("QtyBonus"), i.Numbers("PriceDescExtra"), i.Numbers("UlQty"));
                var unit = i.Int("Unit") is 2 or 3 ? (MaterialUnit)i.Int("Unit") : MaterialUnit.First;
                card.EnsureHasUnit(unit);
                // الكميات بالوحدة الأولى. والمعامل المتغير من كمية القلم بوحدته
                var inUnit = unit == MaterialUnit.First ? quantity[0] : other.ElementAtOrDefault(unit == MaterialUnit.Second ? 0 : 1);
                var factor = unit == MaterialUnit.First ? 1 : card.HasVariableFactor(unit) && inUnit != 0 ? quantity[0] / inUnit : card.UnitFactor(unit);
                if (factor == 0)
                    factor = 1;
                var (own, gross) = (quantity[0] / factor, quantity[0] / factor * price[0]);
                var vatRatio = i.Number("VatRatio");
                var expireDate = XmlText.ToDate(i.Text("ExpireProdDate").Split(',')[0]);
                return new BillItemRequest
                {
                    MaterialId = materialId, Quantity = own, BonusQuantity = quantity.ElementAtOrDefault(1) / factor, Unit = unit, UnitFactor = card.HasVariableFactor(unit) ? factor : null,
                    Price = price[0] * (type.VatSystem == VatSystem.Included ? 1 + vatRatio / 100 : 1) / rate, Discount = gross * price.ElementAtOrDefault(1) / 100 / rate,
                    Extra = gross * price.ElementAtOrDefault(2) / 100 / rate, VatRatio = vatRatio, StoreId = Map(i.Id("StorePtr"), ExchangeKind.Store), CostCenterId = CenterOf(i.Id("CostPtr")),
                    Class = i.Text("ClassPtr"), ExpireDate = expireDate, Notes = i.Text("Note"), SerialNumbers = [.. i.Elements("SerialNumbers").Elements("R").Select(n => n.Text("Sn")).Where(n => n.Length > 0)]
                };
            }).ToList();
            var firstPayment = b.Number("BillFirstPay");
            var method = (PaymentMethod)Math.Clamp(b.Int("BillPayType"), 0, 2);
            return new BillRequest
            {
                BillTypeId = type.Id, Date = date, Items = items, CustomerId = Map(b.Id("BillCustPtr"), ExchangeKind.Customer), AccountId = Map(b.Id("BillCustAcc"), ExchangeKind.Account),
                PaymentMethod = method, FirstPayment = firstPayment / rate, FirstPaymentAccountId = firstPayment == 0 ? null : Map(b.Id("BillFPayAccGuid"), ExchangeKind.Account),
                StoreId = Map(b.Id("BillStoreGuid"), ExchangeKind.Store), CostCenterId = CenterOf(b.Id("BillCostGuid")), BranchId = branchId,
                CurrencyId = Map(b.Id("BillCurrencyGuid"), ExchangeKind.Currency), CurrencyRate = rate, Notes = b.Text("Note"), Security = SecurityOf(b, "BillSecurity"),
                Adjustments = [.. bill.Elements("Disc").Elements("L").Select(l => new BillAdjustmentRequest
                {
                    AccountId = Map(l.Id("DiscAcc"), ExchangeKind.Account) ?? throw new DomainException("XmlReference", Messages.XmlReferenceMissing, ExchangeKind.Account.ToText()),
                    Discount = l.Number("BDiscDisc") / rate, Extra = l.Number("DiscExtra") / rate, ContraAccountId = Map(l.Id("BDiscContraAccGuid"), ExchangeKind.Account), Notes = l.Text("Note")
                })]
            };
        }

        private HashSet<Guid>? _chequeIds;
        private HashSet<(Guid, int)> _chequeNumbers = [];

        private async Task ChequesAsync(IEnumerable<XElement> found, Guid? billId)
        {
            if (_chequeIds is null)
            {
                var old = await s.Cheques.Query().AsNoTracking().Select(c => new { c.Id, c.ChequeTypeId, c.Number }).ToListAsync(ct);
                (_chequeIds, _chequeNumbers) = (old.Select(c => c.Id).ToHashSet(), old.Select(c => (c.ChequeTypeId, c.Number)).ToHashSet());
            }
            foreach (var h in found)
            {
                var (fileId, number, name) = (h.Id("CheckGuid"), h.Int("CheckNumber"), h.Text("CheckNum"));
                try
                {
                    if (!typeOf.TryGetValue(h.Id("CheckTypeGuid"), out var typeId))
                        throw new DomainException("XmlReference", Messages.XmlReferenceMissing, ExchangeKind.ChequeType.ToText());
                    if (await DateReasonAsync(h.Date("CheckDate")) is { } reason)
                        throw new DomainException("Period", reason);
                    var exists = _chequeIds.Contains(fileId);
                    if (Decide(ExchangeKind.Cheque, fileId, number, name, exists, _chequeNumbers.Contains((typeId, number)), r.UpdateCheques, billId is not null && r.RepeatBills) is not var (isNew, id, newNumber))
                        continue;
                    var rate = h.Number("CheckCurVal") is var given && given > 0 ? given : 1;
                    var file = new ChequeFile { InternalNumber = h.Text("CheckIntNum"), InternalFile = h.Text("CheckIntFile"), ExternalFile = h.Text("CheckExtFile"), Date = XmlText.ToDate(h.Text("CheckFileDate")) };
                    var accountId = Map(h.Id("AccPtr"), ExchangeKind.Account) ?? throw new DomainException("XmlReference", Messages.XmlReferenceMissing, ExchangeKind.Account.ToText());
                    var (portfolioId, center1, center2) = (Map(h.Id("CheckAccount2Guid"), ExchangeKind.Account), CenterOf(h.Id("CheckCost1Guid")), Map(h.Id("CheckCost2Guid"), ExchangeKind.CostCenter));
                    var currencyId = Map(h.Id("CheckCurGuid"), ExchangeKind.Currency);
                    var branchId = await BranchOfAsync(h.Id("CheckBrGuid"), Guid.Empty);
                    var request = new ChequeRequest
                    {
                        TypeId = typeId, Direction = h.Int("CheckDir") == (int)ChequeDirection.Paid ? ChequeDirection.Paid : ChequeDirection.Received, Date = h.Date("CheckDate"), DueDate = h.Date("CheckDueDate"),
                        Value = h.Number("CheckVal") / rate, AccountId = accountId, ChequeNumber = name, IssuerName = h.Text("CheckOrgName"), Notes = h.Text("CheckNote"), CurrencyId = currencyId, CurrencyRate = rate,
                        CostCenterId = center1, PortfolioCostCenterId = center2, BranchId = branchId, Number = newNumber, PortfolioAccountId = portfolioId, BillId = billId, File = file, Security = SecurityOf(h, "CheckSec")
                    };
                    _chequeNumbers.Add((typeId, newNumber ?? -1));
                    // عمليات الورقة (قبض وتظهير...) ليست في الملف
                    var note = isNew && h.Int("CheckState") != (int)ChequeState.Pending ? Messages.XmlChequeState : "";
                    Add(ExchangeKind.Cheque, number.ToString(), name, isNew ? ImportAction.Add : ImportAction.Modify, note, async () =>
                    {
                        if (isNew)
                            await s.ChequeService.AddAsync(request, ct, id);
                        else
                            await s.ChequeService.ModifyAsync(id, new ChequeUpdateRequest
                            {
                                Date = request.Date, DueDate = request.DueDate, Value = request.Value, CurrencyId = currencyId, CurrencyRate = rate, AccountId = accountId, PortfolioAccountId = portfolioId,
                                CostCenterId = center1, PortfolioCostCenterId = center2, ChequeNumber = name, IssuerName = request.IssuerName, Notes = request.Notes, File = file, Security = request.Security
                            }, ct);
                        return id;
                    });
                }
                catch (DomainException e)
                {
                    Add(ExchangeKind.Cheque, number.ToString(), name, ImportAction.Ignore, e.Message, null);
                }
            }
        }

        private async Task VouchersAsync()
        {
            var old = await s.Vouchers.Query().AsNoTracking().Select(v => new { v.Id, v.TypeId, v.BranchId, v.Number }).ToListAsync(ct);
            var (oldIds, numbers) = (old.Select(v => v.Id).ToHashSet(), old.Select(v => (v.TypeId, v.BranchId, v.Number)).ToHashSet());
            var branchOfType = await s.VoucherTypes.Query().AsNoTracking().ToDictionaryAsync(t => t.Id, t => t.DefaultBranchId, ct);
            foreach (var p in x.Elements("Pay").Elements("P").OrderBy(p => p.Date("PayDate")).ThenBy(p => p.Int("PayNumber")))
            {
                var (fileId, number, notes, date) = (p.Id("PayGuid"), p.Int("PayNumber"), p.Text("PayNote"), p.Date("PayDate"));
                try
                {
                    if (!typeOf.TryGetValue(p.Id("PayTypeGuid"), out var typeId))
                        throw new DomainException("XmlReference", Messages.XmlReferenceMissing, ExchangeKind.VoucherType.ToText());
                    if (await DateReasonAsync(date) is { } reason)
                        throw new DomainException("Period", reason);
                    var branchId = await BranchOfAsync(p.Id("PayBranchGuid"), branchOfType.GetValueOrDefault(typeId));
                    if (Decide(ExchangeKind.Voucher, fileId, number, notes, oldIds.Contains(fileId), numbers.Contains((typeId, branchId, number)), r.UpdateVouchers, r.RepeatVouchers)
                        is not var (isNew, id, newNumber))
                        continue;
                    var accountId = Map(p.Id("PayAccountGuid"), ExchangeKind.Account);
                    // أسطر الحساب الرئيسي يولّدها السند نفسه
                    var lines = LinesOf(p).FindAll(l => accountId is null || l.AccountId != accountId);
                    var rate = p.Number("PayCurVal") is var given && given > 0 ? given : 1;
                    var request = new VoucherRequest
                    {
                        TypeId = typeId, Date = date, Lines = lines, Number = newNumber, AccountId = accountId, Notes = notes, CurrencyId = Map(p.Id("PayCurrencyGuid"), ExchangeKind.Currency),
                        CurrencyRate = rate, BranchId = branchId, Security = SecurityOf(p, "PaySecurity")
                    };
                    numbers.Add((typeId, branchId, newNumber ?? -1));
                    Add(ExchangeKind.Voucher, number.ToString(), notes, isNew ? ImportAction.Add : ImportAction.Modify, isNew && newNumber is null ? Messages.XmlRenumbered : "", async () =>
                    {
                        if (isNew)
                            await s.VoucherService.AddAsync(request, ct, id);
                        else
                            await s.VoucherService.ModifyAsync(id, request with { Number = null, BranchId = null }, ct);
                        return id;
                    });
                }
                catch (DomainException e)
                {
                    Add(ExchangeKind.Voucher, number.ToString(), notes, ImportAction.Ignore, e.Message, null);
                }
            }
        }

        private async Task EntriesAsync()
        {
            var old = await s.Entries.Query().AsNoTracking().IgnoreAutoIncludes().Select(e => new { e.Id, e.BranchId, e.Number }).ToListAsync(ct);
            var (oldIds, numbers) = (old.Select(e => e.Id).ToHashSet(), old.Select(e => (e.BranchId, e.Number)).ToHashSet());
            foreach (var w in x.Elements("CEntry").Elements("W").OrderBy(w => w.Date("CEntryDate")).ThenBy(w => w.Int("CEntryNumber")))
            {
                var (fileId, number, notes, date) = (w.Id("CEntryGuid"), w.Int("CEntryNumber"), w.Text("CEntryNote"), w.Date("CEntryDate"));
                try
                {
                    if (await DateReasonAsync(date) is { } reason)
                        throw new DomainException("Period", reason);
                    var branchId = await BranchOfAsync(w.Id("CEntryBranch"), Guid.Empty);
                    // رقم القيد تأخذه أيضاً قيود الفواتير والسندات، فلا يمنع تكراره الاستيراد بل يأخذ القيد الرقم التالي
                    var numberIsUsed = numbers.Contains((branchId, number)) || _steps.Exists(step => step is { Kind: ExchangeKind.Bill or ExchangeKind.Cheque or ExchangeKind.Voucher, Run: not null });
                    if (Decide(ExchangeKind.JournalEntry, fileId, number, notes, oldIds.Contains(fileId), false, r.UpdateVouchers, r.RepeatVouchers) is not var (isNew, id, newNumber))
                        continue;
                    if (numberIsUsed)
                        newNumber = null;
                    var rate = w.Number("CEntryCurrencyVal") is var given && given > 0 ? given : 1;
                    var request = new JournalEntryRequest
                    {
                        Date = date, Lines = LinesOf(w), Number = isNew ? newNumber : null, Notes = notes, CurrencyId = Map(w.Id("CEntryCurrencyGuid"), ExchangeKind.Currency), CurrencyRate = rate, BranchId = branchId,
                        Security = SecurityOf(w, "CEntrySecurity"), Post = w.Flag("CEntryIsPosted")
                    };
                    numbers.Add((branchId, newNumber ?? -1));
                    Add(ExchangeKind.JournalEntry, number.ToString(), notes, isNew ? ImportAction.Add : ImportAction.Modify, isNew && newNumber is null ? Messages.XmlRenumbered : "", async () =>
                        isNew ? (await s.EntryService.AddAsync(request, ct, id)).Id : (await s.EntryService.ChangeAsync(id, request with { BranchId = null }, id, ct)).Id);
                }
                catch (DomainException e)
                {
                    Add(ExchangeKind.JournalEntry, number.ToString(), notes, ImportAction.Ignore, e.Message, null);
                }
            }
        }

        /// <summary>المبالغ في الملف بالعملة الأساسية، والخدمات تأخذها بعملة السطر.</summary>
        private List<EntryLineRequest> LinesOf(XElement document) => [.. document.Elements("PayItems").Elements("N").OrderBy(n => n.Int("EntryNumber")).Select(n =>
        {
            var rate = n.Number("EntryCurrencyVal") is var given && given > 0 ? given : 1;
            return new EntryLineRequest
            {
                AccountId = Map(n.Id("EntryAccountGuid"), ExchangeKind.Account) ?? throw new DomainException("XmlReference", Messages.XmlReferenceMissing, ExchangeKind.Account.ToText()),
                Debit = n.Number("EntryDebit") / rate, Credit = n.Number("EntryCredit") / rate, Notes = n.Text("EntryNote"), CostCenterId = CenterOf(n.Id("EntryCostGuid")), Date = XmlText.ToDate(n.Text("EntryDate")),
                CurrencyId = Map(n.Id("EntryCurrencyGuid"), ExchangeKind.Currency) ?? _baseCurrencyId, CurrencyRate = rate, Class = n.Text("EntryClass")
            };
        })];
    }
}
