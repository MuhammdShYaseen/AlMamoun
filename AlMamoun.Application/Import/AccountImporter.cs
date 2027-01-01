using AlMamoun.Application.Accounts;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Accounts;
using AlMamoun.Contracts.DTOs.Import;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Domain.Accounting.JournalEntries;

namespace AlMamoun.Application.Import;

/// <summary>
/// استيراد الحسابات: الختامية أولاً، ثم العادية وكل رئيسي قبل فروعه. الموجود لا يُعدّل. المصدر: الوثائق الرسمية.
/// </summary>
public sealed class AccountImporter(
    IRepository<Account> accounts,
    IRepository<Currency> currencies,
    IRepository<JournalEntry> entries,
    AccountService accountService,
    CardAccess access,
    ImportRunner runner)
{
    internal async Task<ImportReport> ImportAsync(Stream file, AccountImportRequest r, CancellationToken ct)
    {
        var table = await ImportTable.ReadAsync(file, r, ImportKind.Accounts, null, ct);
        await access.EnsureAsync(PermissionSubject.Account, PermissionOperation.Enter, 1, ct);
        return await runner.RunAsync(failed => StudyAsync(table, failed, ct), r.Preview, r.SkipFailed, ct);
    }

    private sealed record Row(ImportLine Line, string Code, string Name, string LatinName, string ParentCode, string FinalCode, bool IsFinal);

    private async Task<List<ImportStep>> StudyAsync(ImportTable table, IReadOnlyDictionary<int, string> failed, CancellationToken ct)
    {
        var used = (await entries.Query().SelectMany(e => e.Lines).Select(l => l.AccountId).Distinct().ToListAsync(ct)).ToHashSet();
        var old = await accounts.Query().AsNoTracking().OrderBy(a => a.Number).Select(a => new { a.Id, a.Code, a.Name, a.LatinName, a.Type }).ToListAsync(ct);
        var currencyOf = (await currencies.Query().AsNoTracking().ToListAsync(ct)).DistinctBy(c => c.Code, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(c => c.Code, c => c.Id, StringComparer.OrdinalIgnoreCase);
        var ids = old.DistinctBy(a => a.Code, StringComparer.OrdinalIgnoreCase).ToDictionary(a => a.Code, a => a.Id, StringComparer.OrdinalIgnoreCase);
        var finals = old.Where(a => a.Type == AccountType.Final).Select(a => a.Code).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var codes = ids.Keys.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var names = old.Select(a => a.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var latinNames = old.Select(a => a.LatinName).Where(n => n.Length > 0).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var rows = table.Lines.ConvertAll(l =>
        {
            var type = table.Text(l, ImportColumn.AccountType) ?? "";
            return new Row(l, table.Text(l, ImportColumn.Code)!, table.Text(l, ImportColumn.Name)!, table.Text(l, ImportColumn.LatinName) ?? "",
                table.Text(l, ImportColumn.ParentCode) ?? "", table.Text(l, ImportColumn.FinalAccountCode)!, ImportTable.Choice<AccountType>(type) == AccountType.Final);
        });
        var repeated = rows.Where(r => r.Code.Length > 0).GroupBy(r => r.Code, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1).Select(g => g.Key)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var steps = new List<ImportStep>();
        var valid = new List<Row>();
        foreach (var row in rows)
            if (failed.TryGetValue(row.Line.Number, out var failure))
                steps.Add(ImportStep.Fail(row.Line.Number, row.Code, row.Name, failure));
            else if (Reason(row) is { } reason)
                steps.Add(ImportStep.Ignore(row.Line.Number, row.Code, row.Name, reason));
            else
                valid.Add(row);

        // الختامي أولاً. ورئيسي كل ختامي هو المذكور في عمود الختامي
        foreach (var row in InOrder([.. valid.Where(r => r.IsFinal)], r => r.FinalCode))
        {
            steps.Add(StepOf(row, row.FinalCode, null));
            finals.Add(row.Code);
        }
        foreach (var row in InOrder([.. valid.Where(r => !r.IsFinal)], r => r.ParentCode))
            steps.Add(finals.Contains(row.FinalCode) ? StepOf(row, row.ParentCode, row.FinalCode)
                : ImportStep.Ignore(row.Line.Number, row.Code, row.Name, Messages.ImportFinalUnknown));
        return steps;

        string? Reason(Row row) =>
            row.Code.Length == 0 ? Messages.ImportCodeEmpty
            : row.Name.Length == 0 ? Messages.ImportNameEmpty
            : codes.Contains(row.Code) ? Messages.ImportCodeExists
            : repeated.Contains(row.Code) ? Messages.ImportCodeRepeated
            : !names.Add(row.Name) ? Messages.ImportNameRepeated
            : row.LatinName.Length > 0 && !latinNames.Add(row.LatinName) ? Messages.ImportLatinNameRepeated : null;

        ImportStep StepOf(Row row, string parentCode, string? finalCode)
        {
            try
            {
                var note = "";
                if (parentCode.Equals(row.Code, StringComparison.OrdinalIgnoreCase))
                    parentCode = "";
                if (parentCode.Length > 0 && !codes.Contains(parentCode))
                    (parentCode, note) = ("", string.Format(Messages.ImportParentUnknown, parentCode));
                else if (parentCode.Length > 0 && ids.TryGetValue(parentCode, out var parentId) && used.Contains(parentId))
                    (parentCode, note) = ("", string.Format(Messages.ImportParentUsed, parentCode));
                codes.Add(row.Code);
                var request = new AccountRequest
                {
                    Code = row.Code, Name = row.Name, LatinName = row.LatinName, Notes = table.Text(row.Line, ImportColumn.Notes),
                    Type = row.IsFinal ? AccountType.Final : AccountType.Normal,
                    CurrencyId = currencyOf.TryGetValue(table.Text(row.Line, ImportColumn.CurrencyCode) ?? "", out var currencyId) ? currencyId : null,
                    BalanceLimitSide = table.Text(row.Line, ImportColumn.BudgetSide) is { } side ? ImportTable.Choice<BalanceLimitSide>(side) ?? BalanceLimitSide.None : null,
                    BalanceLimit = table.Number(row.Line, ImportColumn.Budget)
                };
                return new ImportStep(row.Line.Number, row.Code, row.Name, ImportAction.Add, note, async () => ids[row.Code] = await accountService.AddAsync(request with
                {
                    ParentId = parentCode.Length > 0 ? ids[parentCode] : null, FinalAccountId = finalCode is null ? null : ids[finalCode]
                }, ct));
            }
            catch (DomainException e)
            {
                return ImportStep.Fail(row.Line.Number, row.Code, row.Name, e.Message);
            }
        }
    }

    /// <summary>الحساب الرئيسي قبل فروعه ولو جاء بعدها في الملف. الحلقة تُترك بترتيبها فيبقى أولها بلا رئيسي.</summary>
    private static List<Row> InOrder(List<Row> rows, Func<Row, string> parentOf)
    {
        var byCode = rows.ToDictionary(r => r.Code, StringComparer.OrdinalIgnoreCase);
        var done = new HashSet<Row>();
        var ordered = new List<Row>();
        foreach (var row in rows)
        {
            var path = new Stack<Row>();
            for (var r = row; r is not null && !done.Contains(r) && !path.Contains(r); r = byCode.GetValueOrDefault(parentOf(r)))
                path.Push(r);
            foreach (var r in path)
                if (done.Add(r))
                    ordered.Add(r);
        }
        return ordered;
    }
}
