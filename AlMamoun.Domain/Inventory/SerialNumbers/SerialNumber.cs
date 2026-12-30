namespace AlMamoun.Domain.Inventory.SerialNumbers;

/// <summary>رقم تسلسلي لمادة. الجدول: snc000</summary>
public class SerialNumber : AggregateRoot
{
    public string Value { get; private set; } = string.Empty;  // SN
    public Guid MaterialId { get; private set; }  // MatGUID
    public decimal Quantity { get; private set; }  // Qty

    private SerialNumber() { }

    public SerialNumber(Guid materialId, string value)
    {
        MaterialId = NotEmpty(materialId);
        Value = NotBlank(value, Value, 100);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? value = null)
    {
        Value = NotBlank(value, Value, 100);
    }

    private readonly List<SerialNumberMovement> _movements = [];

    public IReadOnlyList<SerialNumberMovement> Movements => _movements;

    public void AddMovement(SerialNumberMovement movement)
    {
        movement.AttachTo(Id);
        _movements.Add(movement);
    }

    public void RemoveMovement(Guid id) => _movements.RemoveAll(x => x.Id == id);

    /// <summary>ينقل حركات هذه الأقلام إلى مستودع آخر.</summary>
    public void ChangeStore(IReadOnlySet<Guid> billItemIds, Guid storeId)
    {
        foreach (var movement in _movements.Where(m => billItemIds.Contains(m.BillItemId)))
            movement.LinkTo(movement.BillId, storeId);
    }

    /// <summary>+1 عند الدخول و-1 عند الخروج.</summary>
    internal void Move(int direction) => Quantity += direction;

    /// <summary>
    /// يطابق الحركات مع أقلام فواتيرها، والكمية مع الفواتير المرحّلة. المصدر: prcCheckSN.
    /// </summary>
    /// <param name="items">فاتورة كل قلم ومستودعه، وأثره: +1 للإدخال و-1 للإخراج وصفر لغير المرحّل.</param>
    /// <returns>عدد الحركات المصحّحة، وهل تغيّرت الكمية.</returns>
    public (int Movements, bool Quantity) Correct(IReadOnlyDictionary<Guid, (Guid BillId, Guid StoreId, int Effect)> items)
    {
        var known = _movements.FindAll(m => items.ContainsKey(m.BillItemId));
        var corrected = known.Count(m => m.LinkTo(items[m.BillItemId].BillId, items[m.BillItemId].StoreId));
        var quantity = known.Sum(m => items[m.BillItemId].Effect);
        if (known.Count == 0 || quantity == Quantity)
            return (corrected, false);
        Quantity = quantity;
        return (corrected, true);
    }
}
