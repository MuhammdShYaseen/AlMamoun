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

    /// <summary>+1 عند الدخول و-1 عند الخروج.</summary>
    internal void Move(int direction) => Quantity += direction;
}
