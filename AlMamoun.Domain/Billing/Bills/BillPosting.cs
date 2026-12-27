using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.SerialNumbers;
using AlMamoun.Domain.Inventory.Stores;

namespace AlMamoun.Domain.Billing.Bills;

/// <summary>
/// ترحيل الفاتورة إلى المستودعات: يحدّث الأرصدة والسعر الوسطي وآخر سعر، ويحسب الربح. المصدر: prcBill_post.
/// يفحص أيضاً قواعد الأرقام التسلسلية وتاريخ الصلاحية قبل الترحيل.
/// </summary>
/// <param name="findMaterial">يجب أن يعيد الكائن نفسه عند تكرار المعرّف.</param>
/// <param name="findBalance">رصيد المادة في المستودع: (المستودع، المادة). ينشئ رصيداً صفرياً إذا لم يوجد.</param>
/// <param name="findSerials">الأرقام التسلسلية المدخلة على القلم.</param>
/// <param name="findExpireQuantity">المتوفر من مادة القلم في مستودعه بتاريخ الصلاحية نفسه، قبل الترحيل.</param>
/// <param name="checksEachStore">تُفحص الكمية في مستودع القلم وحده، وإلا ففي كل المستودعات.</param>
/// <param name="preventsNegativeStock">فاتورة الإخراج التي تجعل الكمية سالبة تُرفض، وإلا ينبّه عليها فقط.</param>
public sealed class BillPosting(
    Func<Guid, Material> findMaterial,
    Func<Guid, Guid, StoreBalance> findBalance,
    Func<BillItem, IReadOnlyList<SerialNumber>>? findSerials = null,
    Func<BillItem, decimal>? findExpireQuantity = null,
    bool checksEachStore = true,
    bool preventsNegativeStock = false)
{
    /// <param name="customerHasOverduePayments">دفعات متأخرة على الزبون، مع تفعيل خيار التنبيه إليها. الأصل ينبّه أيضاً ولا يمنع.</param>
    public IReadOnlyList<DomainWarning> Post(Bill bill, BillType type, bool customerHasOverduePayments = false)
    {
        if (bill.IsPosted)
            throw new DomainException("AlreadyPosted", Messages.BillAlreadyPosted, bill.Number);

        foreach (var item in bill.Items)
        {
            var material = findMaterial(item.MaterialId);
            SerialNumberRules.Check(item, material, type, SerialsOf(item));
            ExpireDateRules.Check(item, material, type, findExpireQuantity?.Invoke(item) ?? 0);
        }

        bill.RecalculateTotals(findMaterial);
        var warnings = Apply(bill, type, posting: true);
        if (customerHasOverduePayments && type.IsOutput)
            warnings.Add(new("MamE0039", bill.CustomerId, Messages.CustomerHasOverduePayments, bill.CustomerName));
        return warnings;
    }

    /// <summary>
    /// بعد فك الترحيل أو الترحيل بتاريخ قديم يجب إعادة ترحيل الفواتير اللاحقة ليصح السعر الوسطي،
    /// لأن الوسطي المتحرك يعتمد على الترتيب الزمني.
    /// </summary>
    public IReadOnlyList<DomainWarning> Unpost(Bill bill, BillType type)
    {
        if (!bill.IsPosted)
            throw new DomainException("NotPosted", Messages.BillNotPosted, bill.Number);

        return Apply(bill, type, posting: false);
    }

    private IReadOnlyList<SerialNumber> SerialsOf(BillItem item) => findSerials?.Invoke(item) ?? [];

    private List<DomainWarning> Apply(Bill bill, BillType type, bool posting)
    {
        var direction = posting ? type.Direction : -type.Direction;
        var warnings = new List<DomainWarning>();
        var profits = 0m;

        foreach (var item in bill.Items)
        {
            var material = findMaterial(item.MaterialId);
            var price = item.UnitPrice(material);
            var extra = item.UnitExtra(bill, material);
            var discount = item.UnitDiscount(bill, material);
            var unitCost = price + (type.ExtraAffectsCost ? extra : 0) - (type.DiscountAffectsCost ? discount : 0);

            var balance = findBalance(bill.StoreOf(item), material.Id);
            balance.Apply(direction * (item.Quantity + item.BonusQuantity));
            foreach (var serial in SerialsOf(item))
                serial.Move(direction);
            material.ApplyMovement(direction, item.Quantity, item.BonusQuantity, unitCost, type.AffectsCostPrice);
            // المناقلة لا تغيّر مجموع المستودعات، بل ينقص لحظة بين فاتورتيها
            if (direction < 0 && (checksEachStore || !type.IsTransfer))
                warnings.AddRange(material.CheckStock(
                    checksEachStore ? balance.Quantity : material.Quantity, preventsNegativeStock && posting));
            if (posting && type.AffectsLastPrice)
                material.RecordLastPrice(price, bill.Date,
                    bill.CurrencyId == material.CurrencyId ? bill.CurrencyRate : material.CurrencyRate);

            // المصدر: fnGetProfit
            item.SetProfits(item.Quantity * (price - material.AveragePrice
                    + (type.ExtraAffectsProfit ? extra : 0) - (type.DiscountAffectsProfit ? discount : 0))
                - material.AveragePrice * item.BonusQuantity);
            profits += item.Profits;
        }

        bill.MarkPosted(posting, profits);
        return warnings;
    }
}
