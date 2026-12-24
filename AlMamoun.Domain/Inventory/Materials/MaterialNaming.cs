namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>أدوات توليد رمز المادة واسمها من خصائصها. المصدر: prcReGenerateMatCodeAndName.</summary>
public static class MaterialNaming
{
    private static readonly MaterialCodingField[] Attributes =
    [
        MaterialCodingField.Color, MaterialCodingField.Origin, MaterialCodingField.Position, MaterialCodingField.Company,
        MaterialCodingField.Provenance, MaterialCodingField.Quality, MaterialCodingField.Model, MaterialCodingField.Dimensions
    ];

    /// <summary>اسم المادة بعد حذف قيم خصائصها منه. يُحسب قبل تغيير الخصائص. المصدر: fnDelSubStr.</summary>
    public static string BaseName(Material material)
    {
        var name = material.Name;
        foreach (var value in Attributes.Select(a => ValueOf(material, a)).Where(v => v.Length > 0))
        {
            var index = name.IndexOf(value, StringComparison.OrdinalIgnoreCase);
            if (index >= 0)
                name = name[..index] + name[Math.Min(index + value.Length + 1, name.Length)..];
        }
        return name.Trim();
    }

    /// <summary>قيمة الخاصية في بطاقة المادة. الاسم والمجموعة ليسا من خصائصها.</summary>
    public static string ValueOf(Material material, MaterialCodingField field) => field switch
    {
        MaterialCodingField.Dimensions => material.Dimensions,
        MaterialCodingField.Origin => material.Origin,
        MaterialCodingField.Position => material.Position,
        MaterialCodingField.Company => material.Company,
        MaterialCodingField.Color => material.Color,
        MaterialCodingField.Provenance => material.Provenance,
        MaterialCodingField.Quality => material.Quality,
        MaterialCodingField.Model => material.Model,
        _ => string.Empty
    };
}
