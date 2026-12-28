using System.Text.RegularExpressions;

namespace AlMamoun.Application.Files;

internal static partial class DatabaseNames
{
    /// <summary>اسم قاعدة ينشئها البرنامج.</summary>
    public static void EnsureValid(string name)
    {
        if (!Valid().IsMatch(name))
            throw new DomainException("DatabaseName", Messages.DatabaseNameInvalid);
    }

    [GeneratedRegex(@"^[\p{L}_][\p{L}\p{N}_]{0,99}$")]
    private static partial Regex Valid();
}
