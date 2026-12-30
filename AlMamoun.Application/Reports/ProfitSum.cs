using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Application.Reports;

/// <summary>مجموع الإخراج ناقص الإدخال أثناء الحساب.</summary>
internal sealed class ProfitSum
{
    private decimal _quantity, _bonus, _quantity2, _quantity3, _value, _discount, _extra, _vat, _cost, _bonusCost;

    public decimal Sales { get; private set; }
    public decimal Profits => Sales - _cost;

    /// <param name="factor">كم وحدة أولى في وحدة التقرير.</param>
    public void Add(StockLine l, decimal factor)
    {
        var sign = l.IsInput ? -1 : 1;
        _quantity += sign * l.Quantity / factor;
        _bonus += sign * l.Bonus / factor;
        _quantity2 += sign * l.Quantity2;
        _quantity3 += sign * l.Quantity3;
        _value += sign * l.Value;
        _discount += sign * l.Discount;
        _extra += sign * l.Extra;
        _vat += sign * l.Vat;
        _cost += sign * l.Cost;
        _bonusCost += sign * l.UnitCost * l.Bonus;
        Sales += sign * SalesOf(l);
    }

    /// <summary>ما حُسب منه الربح عند الترحيل. صفر لغير المرحّلة.</summary>
    internal static decimal SalesOf(StockLine l) => l.IsPosted ? l.Cost + l.Profits : 0;

    public ProfitTotals ToTotals() => new(_quantity, _bonus, _quantity2, _quantity3, _value, _discount, _extra, _vat, Sales, _cost, _bonusCost);
}
