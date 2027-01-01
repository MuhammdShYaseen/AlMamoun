namespace AlMamoun.Domain.Security;

/// <summary>من يصل إلى بطاقة بعينها: خانة لكل مستخدم حسب رقمه. الجدول: isx000</summary>
public class CardPermission : AggregateRoot
{
    public Guid ObjectId { get; private set; }  // ObjGuid
    public int Type { get; private set; }
    public long Mask1 { get; private set; }
    public long Mask2 { get; private set; }
    public long Mask3 { get; private set; }
    public long Mask4 { get; private set; }

    /// <summary>من رقمه أكبر لا خانة له. المصدر: fnGetUserOrder_Mask.</summary>
    public const int MaxUserNumber = MasksCount * BitsPerMask;

    private const int MasksCount = 4;
    private const int BitsPerMask = 63;

    /// <summary>قيمة Type لبطاقة أُضيفت بعد تفعيل الخيار. المصدر: prcItemSecurityExtended_InstallTable.</summary>
    private const int AddedLater = 3;

    private CardPermission() { }

    public CardPermission(Guid objectId)
    {
        ObjectId = NotEmpty(objectId);
    }

    /// <summary>البطاقة الجديدة يصل إليها من يصل إلى أبيها.</summary>
    public static CardPermission LikeParent(Guid objectId, CardPermission parent) => new(objectId)
    {
        Type = AddedLater, Mask1 = parent.Mask1, Mask2 = parent.Mask2, Mask3 = parent.Mask3, Mask4 = parent.Mask4
    };

    /// <summary>البطاقة الجديدة التي لا أب لها يصل إليها المدراء وحدهم.</summary>
    public static CardPermission ForAdmins(Guid objectId, IEnumerable<int> adminNumbers)
    {
        var result = new CardPermission(objectId) { Type = AddedLater };
        foreach (var number in adminNumbers)
            result.Set(number, true);
        return result;
    }

    /// <summary>مكان المستخدم: رقم القناع من 1 إلى 4، وخانته فيه. من لا خانة له يأخذ صفراً.</summary>
    public static (int Mask, long Bit) PlaceOf(int userNumber) => userNumber is >= 1 and <= MaxUserNumber
        ? ((userNumber - 1) / BitsPerMask + 1, 1L << ((userNumber - 1) % BitsPerMask))
        : (1, 0);

    public void Set(int userNumber, bool isAllowed)
    {
        var (mask, bit) = PlaceOf(userNumber);
        long Change(int number, long value) => number != mask ? value : isAllowed ? value | bit : value & ~bit;
        (Mask1, Mask2, Mask3, Mask4) = (Change(1, Mask1), Change(2, Mask2), Change(3, Mask3), Change(4, Mask4));
    }
}
