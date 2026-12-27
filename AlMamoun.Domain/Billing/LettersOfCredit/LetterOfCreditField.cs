using System.Globalization;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Domain.Billing.LettersOfCredit;

/// <summary>بند كلفة في نمط الاعتماد، مثل الشحن أو الجمارك، وطريقة توزيعه. الجدول: lbtf000</summary>
public class LetterOfCreditField : Entity
{
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public Guid LetterOfCreditBillTypeId { get; private set; }  // ParentGUID
    public CostApportionment Method { get; private set; } = CostApportionment.Value;  // FieldId
    public int Number { get; private set; }  // Ord

    private LetterOfCreditField() { }

    public LetterOfCreditField(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    /// <param name="isUsed">هل له قيمة في فاتورة؟ تغيير الطريقة بعدها يخالف ما وُزّع على أقلامها.</param>
    public void Update(string? name, string? latinName, CostApportionment? method, bool isUsed)
    {
        Ensure(method is null || Enum.IsDefined(method.Value), "LetterOfCreditMethod", Messages.LetterOfCreditMethodInvalid, Name);
        Ensure(!isUsed || method is null || method == Method, "LetterOfCreditFieldUsed", Messages.LetterOfCreditFieldInUse, Name);
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Method = method ?? Method;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        LetterOfCreditBillTypeId = parentId;
        Number = number;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "LetterOfCreditFieldUsed", Messages.LetterOfCreditFieldInUse, Name);

    /// <summary>
    /// حصة كل قلم من قيمة البند، ومجموع الحصص هو القيمة نفسها. القلم الذي لا سعر له لا يأخذ شيئاً، لأن القيد لا يُسجّل له إضافة.
    /// وتعيد قاموساً فارغاً إذا لم يكن في الأقلام ما يُوزَّع عليه.
    /// </summary>
    public IReadOnlyDictionary<Guid, decimal> Apportion(decimal value, Bill bill, Func<Guid, Material> findMaterial)
    {
        var weights = bill.Items.OrderBy(i => i.Number).Select(i => (i.Id, Weight: WeightOf(i, findMaterial(i.MaterialId)))).Where(x => x.Weight > 0).ToList();
        var total = weights.Sum(x => x.Weight);
        var shares = weights.ToDictionary(x => x.Id, x => value * x.Weight / total);
        // باقي القسمة على القلم الأخير، حتى لا يضيع شيء من القيمة
        if (weights.Count > 0)
            shares[weights[^1].Id] += value - shares.Values.Sum();
        return shares;
    }

    private decimal WeightOf(BillItem item, Material material) => item.Price == 0 ? 0 : Method switch
    {
        CostApportionment.Value => item.Price * item.QuantityInUnit(material),
        CostApportionment.Quantity => item.Quantity,
        CostApportionment.Dimensions => item.Quantity * NumberIn(material.Dimensions),
        CostApportionment.Origin => item.Quantity * NumberIn(material.Origin),
        CostApportionment.Position => item.Quantity * NumberIn(material.Position),
        CostApportionment.Company => item.Quantity * NumberIn(material.Company),
        CostApportionment.Color => item.Quantity * NumberIn(material.Color),
        CostApportionment.Provenance => item.Quantity * NumberIn(material.Provenance),
        CostApportionment.Quality => item.Quantity * NumberIn(material.Quality),
        CostApportionment.Model => item.Quantity * NumberIn(material.Model),
        _ => 0
    };

    /// <summary>الرقم المكتوب في حقل نصي من بطاقة المادة، أو صفر إذا لم يكن رقماً.</summary>
    private static decimal NumberIn(string text) =>
        decimal.TryParse(text, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out var number) ? number : 0;
}
