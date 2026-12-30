using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Application.Reports;

/// <summary>مجموع أقلام أثناء الحساب.</summary>
internal sealed class StockSum
{
    private decimal _quantity, _bonus, _quantity2, _quantity3, _value, _discount, _extra, _vat, _cost;
    private int _moves;
    private readonly HashSet<Guid> _bills = [];

    public decimal Moved => _quantity + _bonus;

    /// <param name="factor">كم وحدة أولى في وحدة التقرير.</param>
    public void Add(StockLine l, decimal factor)
    {
        _quantity += l.Quantity / factor;
        _bonus += l.Bonus / factor;
        _quantity2 += l.Quantity2;
        _quantity3 += l.Quantity3;
        _value += l.Value;
        _discount += l.Discount;
        _extra += l.Extra;
        _vat += l.Vat;
        if (!l.IsInput)
            _cost += l.Cost;
        _moves++;
        _bills.Add(l.BillId);
    }

    public StockTotals ToTotals() => new(_quantity, _bonus, _quantity2, _quantity3, _value, _discount, _extra, _vat, _cost, _moves, _bills.Count);
}

/// <summary>سطر تقرير أثناء الحساب: ما قبل المدة، وما دخل وخرج في كل فترة.</summary>
internal sealed class StockBucket(StockKey[] keys, StockLine first, int periods)
{
    public StockKey[] Keys => keys;
    /// <summary>لاسم الوحدة، إذا كانت المادة من أبعاد السطر.</summary>
    public StockLine First => first;
    public StockSum[] In { get; } = [.. Enumerable.Range(0, periods).Select(_ => new StockSum())];
    public StockSum[] Out { get; } = [.. Enumerable.Range(0, periods).Select(_ => new StockSum())];
    public StockSum AllIn { get; } = new();
    public StockSum AllOut { get; } = new();
    public decimal Opening, OpeningValue, Quantity, Quantity2, Quantity3, Value, SoldQuantity;
    /// <summary>بالوحدة الأولى، لتوزيعها على وحدات المادة.</summary>
    public decimal FirstUnitQuantity;
    public DateTime? FirstPurchase, LastSale, LastMove;
    public HashSet<Guid> MaterialIds { get; } = [];

    /// <param name="period">رقم الفترة، أو -1 لما قبل المدة.</param>
    /// <param name="price">سعر الوحدة الأولى في آخر المدة.</param>
    /// <param name="openingPrice">وسعرها قبل أولها.</param>
    public void Add(StockLine l, decimal factor, int period, decimal price, decimal openingPrice)
    {
        MaterialIds.Add(l.Card.Id);
        if (l.Item is null)
            return;
        var sign = l.IsInput ? 1 : -1;
        Quantity += l.Signed / factor;
        Quantity2 += sign * l.Quantity2;
        Quantity3 += sign * l.Quantity3;
        FirstUnitQuantity += l.Signed;
        Value += l.Signed * price;
        if (period < 0)
        {
            Opening += l.Signed / factor;
            OpeningValue += l.Signed * openingPrice;
            return;
        }
        (l.IsInput ? In : Out)[period].Add(l, factor);
        (l.IsInput ? AllIn : AllOut).Add(l, factor);
        LastMove = LastMove is { } latest && latest > l.Date ? latest : l.Date;
        if (l.IsSale)
        {
            SoldQuantity += l.Quantity / factor;
            LastSale = LastSale is { } last && last > l.Date ? last : l.Date;
        }
        else if (l.IsPurchase)
            FirstPurchase = FirstPurchase is { } earliest && earliest < l.Date ? earliest : l.Date;
    }
}
