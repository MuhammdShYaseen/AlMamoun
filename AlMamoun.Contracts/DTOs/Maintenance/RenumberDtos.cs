namespace AlMamoun.Contracts.DTOs.Maintenance;

/// <summary>إعادة ترقيم المستندات من تاريخ محدد، حسب التاريخ ثم الرقم الحالي.</summary>
public sealed record RenumberRequest
{
    /// <summary>ما قبل هذا التاريخ لا يتغير، ويبدأ الترقيم بعد أكبر رقم فيه.</summary>
    public required DateTime From { get; init; }
    /// <summary>ترقيم كل القيود، اليدوية والمولّدة، لكل فرع على حدة.</summary>
    public bool JournalEntries { get; init; }
    /// <summary>أنماط السندات التي يُعاد ترقيمها. لكل نمط وفرع ترقيمه.</summary>
    public IReadOnlyList<Guid> VoucherTypeIds { get; init; } = [];
    /// <summary>أنماط الفواتير. نمط الفاتورة المقابلة في المناقلة والتجميع يُضاف وحده. بيان القيد يبقى بالرقم القديم حتى يُعاد توليده.</summary>
    public IReadOnlyList<Guid> BillTypeIds { get; init; } = [];
    /// <summary>ترقيم واحد متسلسل لكل أنماط الفواتير المحددة، بدل ترقيم لكل نمط.</summary>
    public bool MergesBillTypes { get; init; }
    /// <summary>أنماط الأوراق المالية. الرقم الداخلي للورقة، لا الرقم المطبوع عليها.</summary>
    public IReadOnlyList<Guid> ChequeTypeIds { get; init; } = [];
}

/// <summary>عدد ما تغيّر رقمه.</summary>
public sealed record RenumberResult(int JournalEntries, int Vouchers, int Bills = 0, int Cheques = 0);
