namespace AlMamoun.Application.Years;

/// <summary>جزء من رصيد بتاريخه الأصلي.</summary>
/// <param name="Value">بالعملة الأساسية، وللبضاعة كمية.</param>
internal sealed record YearAge(DateTime Date, decimal Value, Guid CurrencyId = default, decimal CurrencyRate = 0);

/// <summary>رصيد حساب في مركز وفرع، دون ما نُقل منه استحقاقاً.</summary>
/// <param name="Balance">بالعملة الأساسية: موجب للمدين.</param>
/// <param name="CurrencyBalance">بعملة الحساب.</param>
internal sealed record YearBalance(
    Guid AccountId, Guid CostCenterId, Guid BranchId, Guid CurrencyId, decimal Balance, decimal CurrencyBalance, IReadOnlyList<YearAge> Ages);

/// <param name="SourceId">الفاتورة، أو الاستحقاق الافتتاحي، في الملف القديم.</param>
/// <param name="Value">ما بقي منه بعملته.</param>
internal sealed record YearDue(
    Guid SourceId, Guid AccountId, Guid CostCenterId, Guid BranchId, Guid BillTypeId, bool IsReceivable, decimal Value, decimal BaseValue, Guid CurrencyId, decimal CurrencyRate,
    DateTime DueDate, DateTime OriginDate, string Notes);

/// <param name="Price">سعر الوحدة الأولى بالعملة الأساسية.</param>
/// <param name="AccountId">حساب بضاعة أول المدة لهذه المادة.</param>
internal sealed record YearGoods(
    Guid MaterialId, Guid StoreId, Guid BranchId, DateTime ExpireDate, decimal Quantity, decimal Quantity2, decimal Quantity3, decimal Price, Guid AccountId,
    IReadOnlyList<string> Serials, IReadOnlyList<YearAge> Ages);

/// <summary>كل ما يُنقل إلى السنة الجديدة، مقروءاً من الملف الحالي.</summary>
/// <param name="Totals">رصيد كل حساب منقول كاملاً، ليُطابق في النهاية مع الملف الجديد.</param>
internal sealed record YearSnapshot(
    DateTime PeriodEnd, DateTime Start, DateTime NewPeriodEnd, Guid ResultAccountId, Guid VoucherTypeId, Guid BaseCurrencyId, bool GoodsEntry, decimal Result,
    IReadOnlyList<YearBalance> Balances, IReadOnlyDictionary<Guid, decimal> Totals, IReadOnlyList<YearDue> Dues, IReadOnlyList<YearGoods> Goods,
    IReadOnlyList<YearGoods> Negative, IReadOnlyList<Guid> Cheques, int ChequesLeft, IReadOnlyList<Guid> Orders, int LaterDocuments)
{
    /// <summary>بمعرّفات البطاقات في ملف آخر. بطاقتان لهما هناك بطاقة واحدة يُجمع رصيداهما.</summary>
    public YearSnapshot In(IReadOnlyDictionary<Guid, Guid> map)
    {
        if (map.Count == 0)
            return this;
        Guid Of(Guid id) => map.GetValueOrDefault(id, id);
        return this with
        {
            ResultAccountId = Of(ResultAccountId), VoucherTypeId = Of(VoucherTypeId), BaseCurrencyId = Of(BaseCurrencyId),
            Balances = [.. Balances.Select(b => b with
            {
                AccountId = Of(b.AccountId), CostCenterId = Of(b.CostCenterId), BranchId = Of(b.BranchId), CurrencyId = Of(b.CurrencyId), Ages = Ages(b.Ages)
            })],
            Totals = Totals.GroupBy(t => Of(t.Key)).ToDictionary(g => g.Key, g => g.Sum(t => t.Value)),
            Dues = [.. Dues.Select(d => d with
            {
                AccountId = Of(d.AccountId), CostCenterId = Of(d.CostCenterId), BranchId = Of(d.BranchId), BillTypeId = Of(d.BillTypeId), CurrencyId = Of(d.CurrencyId)
            })],
            Goods = [.. Goods.Select(g => g with
            {
                MaterialId = Of(g.MaterialId), StoreId = Of(g.StoreId), BranchId = Of(g.BranchId), AccountId = Of(g.AccountId), Ages = Ages(g.Ages)
            })]
        };

        IReadOnlyList<YearAge> Ages(IReadOnlyList<YearAge> ages) => [.. ages.Select(a => a with { CurrencyId = Of(a.CurrencyId) })];
    }
}
