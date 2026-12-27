using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.LettersOfCredit;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Application.Bills;

/// <summary>
/// كلف الاعتماد المسجّلة لفاتورة، وحصص أقلامها منها. الحصص داخلة في إضافات الأقلام، ولا تُخزَّن وحدها، بل تُحسب من القيم كل مرة كالأصل.
/// </summary>
public sealed class BillLetterCosts(
    IRepository<LetterOfCreditValue> values,
    IRepository<LetterOfCreditBill> links,
    IRepository<LetterOfCreditBillType> types)
{
    internal sealed record Cost(LetterOfCreditField Field, LetterOfCreditValue Value);

    /// <summary>قيم الفاتورة بترتيب بنودها.</summary>
    internal async Task<List<Cost>> LoadAsync(Guid billId, CancellationToken ct)
    {
        var stored = await values.Query().Where(v => v.BillId == billId).ToListAsync(ct);
        if (stored.Count == 0)
            return [];
        var ids = stored.ConvertAll(v => v.LetterOfCreditFieldId);
        var fields = (await types.Query().Where(t => t.Fields.Any(f => ids.Contains(f.Id))).ToListAsync(ct))
            .SelectMany(t => t.Fields).ToDictionary(f => f.Id);
        return [.. stored.Where(v => fields.ContainsKey(v.LetterOfCreditFieldId)).Select(v => new Cost(fields[v.LetterOfCreditFieldId], v)).OrderBy(c => c.Field.Number)];
    }

    /// <summary>المصدر: fnIsLCBill.</summary>
    internal async Task<bool> IsLinkedAsync(Guid billId, CancellationToken ct)
    {
        var ids = types.Query().Select(t => t.Id);
        return await links.Query().AnyAsync(l => l.BillId == billId && ids.Contains(l.LetterOfCreditBillTypeId), ct);
    }

    /// <summary>مجموع حصص كل قلم.</summary>
    /// <param name="strict">يرمي خطأ إذا كان لبند قيمة ولا قلم تُوزَّع عليه، حتى لا تضيع.</param>
    internal static Dictionary<Guid, decimal> SharesOf(IEnumerable<Cost> costs, Bill bill, Func<Guid, Material> findMaterial, bool strict)
    {
        var total = new Dictionary<Guid, decimal>();
        foreach (var cost in costs)
        {
            var shares = cost.Field.Apportion(cost.Value.Value, bill, findMaterial);
            if (strict && cost.Value.Value != 0 && shares.Count == 0)
                throw new DomainException("LetterOfCreditBasis", Messages.LetterOfCreditNoBasis, cost.Field.Name);
            foreach (var (itemId, amount) in shares)
                total[itemId] = total.GetValueOrDefault(itemId) + amount;
        }
        return total;
    }

    /// <summary>يضيف حصص الكلف المسجّلة إلى أقلام كُتبت من جديد بإضافاتها وحدها.</summary>
    internal async Task AddToAsync(Bill bill, Func<Guid, Material> findMaterial, CancellationToken ct)
    {
        if (await LoadAsync(bill.Id, ct) is { Count: > 0 } costs)
            bill.ReplaceCosts(new Dictionary<Guid, decimal>(), SharesOf(costs, bill, findMaterial, strict: true));
    }

    /// <summary>فاتورة حُذفت دون ربط قد تبقى لها قيم. المصدر: trg_bu000_delete.</summary>
    internal async Task RemoveAsync(Guid billId, CancellationToken ct) =>
        values.RemoveRange(await values.Query().Where(v => v.BillId == billId).ToListAsync(ct));
}
