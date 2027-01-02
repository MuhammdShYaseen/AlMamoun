namespace AlMamoun.Contracts.DTOs.Settings;

/// <summary>اسم الحقل بدل اسمه الأصلي. ما لا يُرسل يبقى كما هو.</summary>
public sealed record FieldNameRequest
{
    public string? Name { get; init; }
    public string? LatinName { get; init; }
}

/// <param name="Field">رقم الحقل في البرنامج، مثل 1095 سعر الجملة و1100 سعر المستهلك و977 إلى 980 حقول الفاتورة.</param>
public sealed record FieldNameResponse(int Field, string Name, string LatinName);
