namespace AlMamoun.Contracts.DTOs.Maintenance;

/// <summary>إعادة ترقيم القيود والسندات من تاريخ محدد، حسب التاريخ ثم الرقم الحالي، ولكل فرع على حدة.</summary>
public sealed record RenumberRequest
{
    /// <summary>ما قبل هذا التاريخ لا يتغير، ويبدأ الترقيم بعد أكبر رقم فيه.</summary>
    public required DateTime From { get; init; }
    /// <summary>ترقيم كل القيود، اليدوية والمولّدة.</summary>
    public bool JournalEntries { get; init; }
    /// <summary>أنماط السندات التي يُعاد ترقيمها. لكل نمط ترقيمه.</summary>
    public IReadOnlyList<Guid> VoucherTypeIds { get; init; } = [];
}

/// <summary>عدد ما تغيّر رقمه.</summary>
public sealed record RenumberResult(int JournalEntries, int Vouchers);
