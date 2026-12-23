namespace AlMamoun.Contracts.DTOs.Customers;

/// <summary>زبون أو مورد. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record CustomerRequest
{
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>حساب موجود للزبون. إذا لم يُرسل يُنشأ له حساب جديد باسمه، ويلزم عندها AccountCode و ParentAccountId.</summary>
    public Guid? AccountId { get; init; }
    public string? AccountCode { get; init; }
    public Guid? ParentAccountId { get; init; }
    /// <summary>السعر الذي يباع به للزبون: 0 جملة، 1 نصف جملة، 2 تصدير، 3 موزع، 4 مفرق، 5 مستهلك.</summary>
    public int? DefaultPrice { get; init; }
    public decimal? DiscountRatio { get; init; }
    public Guid? AddedValueAccountId { get; init; }
    public Guid? CostCenterId { get; init; }
    public string? Phone { get; init; }
    public string? Mobile { get; init; }
    public string? Email { get; init; }
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? Country { get; init; }
    public string? Notes { get; init; }
}

public sealed record CustomerResponse(
    Guid Id, int Number, string Name, string LatinName, Guid AccountId, string AccountCode, decimal Debit, decimal Credit,
    string Phone, string Mobile, string Email, string Address, string City, string Country, string Notes)
{
    /// <summary>موجب إذا كان الزبون مديناً لنا.</summary>
    public decimal Balance => Debit - Credit;
}
