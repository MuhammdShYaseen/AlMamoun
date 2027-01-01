using AlMamoun.Contracts.DTOs.Import;

namespace AlMamoun.Application.Import;

/// <summary>سطر بعد دراسته: ماذا سيُفعل به، وكيف.</summary>
/// <param name="Run">الحفظ، ويعيد المعرّف. null لما لا يُحفظ.</param>
/// <param name="IsListed">false لما يُضاف ضمناً، مثل مجموعة جديدة.</param>
internal sealed record ImportStep(int Line, string Code, string Name, ImportAction Action, string Note, Func<Task<Guid>>? Run, bool IsListed = true)
{
    public static ImportStep Ignore(int line, string code, string name, string note) => new(line, code, name, ImportAction.Ignore, note, null);
    public static ImportStep Fail(int line, string code, string name, string note) => new(line, code, name, ImportAction.Failed, note, null);
}

/// <summary>يدرس الملف كله ثم يحفظه في عملية واحدة. لا يبقى شيء من ملف فشل، إلا إذا طُلب تجاوز السطور الفاشلة.</summary>
public sealed class ImportRunner(IUnitOfWork unitOfWork)
{
    /// <summary>كل سطر فاشل يعيد العملية من أولها، فلا معنى للاستمرار بعد هذا العدد.</summary>
    private const int MaxFailures = 50;

    /// <summary>سطر رفض البرنامج حفظه.</summary>
    private sealed class LineException(int line, DomainException reason) : Exception(reason.Message, reason)
    {
        public int Line { get; } = line;
        public DomainException Reason { get; } = reason;
    }

    /// <param name="study">يأخذ السطور التي فشلت سابقاً مع أسبابها، ويُستدعى من جديد بعد كل فشل. الكيانات التي يحمّلها لا تُستعمل عند الحفظ.</param>
    internal async Task<ImportReport> RunAsync(Func<IReadOnlyDictionary<int, string>, Task<List<ImportStep>>> study, bool preview, bool skipFailed, CancellationToken ct)
    {
        if (preview)
            return ToReport(await study(new Dictionary<int, string>()), []);
        var failed = new Dictionary<int, string>();
        while (true)
            try
            {
                return await unitOfWork.ExecuteAsync(async () =>
                {
                    var steps = await study(failed);
                    if (!skipFailed && steps.Find(s => s.Action == ImportAction.Failed) is { } first)
                        throw new DomainException("ImportLine", Messages.ImportLineFailed, first.Line, first.Note);
                    var ids = new Dictionary<ImportStep, Guid>(ReferenceEqualityComparer.Instance);
                    foreach (var step in steps.Where(s => s.Run is not null))
                        try
                        {
                            ids[step] = await step.Run!();
                            await unitOfWork.SaveAndForgetAsync(ct);
                        }
                        catch (DomainException reason)
                        {
                            throw new LineException(step.Line, reason);
                        }
                    return ToReport(steps, ids);
                }, ct);
            }
            catch (LineException e) when (skipFailed && failed.Count < MaxFailures && e.Line > 0 && !failed.ContainsKey(e.Line))
            {
                failed[e.Line] = e.Reason.Message;
            }
            catch (LineException e)
            {
                throw new DomainException(e.Reason.Code, Messages.ImportLineFailed, e.Line, e.Reason.Message);
            }
    }

    private static ImportReport ToReport(List<ImportStep> steps, Dictionary<ImportStep, Guid> ids)
    {
        var rows = steps.Where(s => s.IsListed).OrderBy(s => s.Line).ToList();
        int Count(ImportAction action) => rows.Count(s => s.Action == action);
        return new ImportReport(Count(ImportAction.Add), Count(ImportAction.Modify), Count(ImportAction.Ignore), Count(ImportAction.Failed),
            [.. rows.Select(s => new ImportRow(s.Line, s.Code, s.Name, s.Action, s.Action.ToText(), s.Note, ids.TryGetValue(s, out var id) ? id : null))]);
    }
}
