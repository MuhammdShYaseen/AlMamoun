namespace AlMamoun.Domain.Settings;

/// <summary>مدة ملف داخل مجموعة تُدمج.</summary>
public readonly record struct FilePeriod(string Name, DateTime Start, DateTime End);

/// <summary>أي الملفات سنة لاحقة لملف معها في المجموعة؟ رصيدها الافتتاحي هو حركة ذلك الملف نفسها، فلا يُحسب معها.</summary>
public static class MergedPeriods
{
    /// <summary>
    /// أسماء الملفات التي تكمل ملفاً قبلها. الملفات المتزامنة، كقواعد الفروع، يبقى لكل منها رصيده الافتتاحي.
    /// تُرفض المجموعة التي بين ملفاتها سنة ناقصة، لأن رصيد ما بعدها فيه حركات لا يحملها أي ملف منها.
    /// </summary>
    public static HashSet<string> ContinuationsOf(IReadOnlyCollection<FilePeriod> files)
    {
        var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var file in files)
        {
            if (files.Any(f => f.End.Date.AddDays(1) == file.Start.Date))
                result.Add(file.Name);
            else if (files.Any(f => f.End < file.Start) && !files.Any(f => f.Start < file.Start && f.End >= file.Start))
                throw new DomainException("FilesGap", Messages.FilesGap, file.Name, file.Start.AddDays(-1).ToString("yyyy-MM-dd"));
        }
        return result;
    }
}
