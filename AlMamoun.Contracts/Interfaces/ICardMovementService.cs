using AlMamoun.Contracts.DTOs.Maintenance;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>نقل حركات بطاقة إلى أخرى، لتصحيح إدخال خاطئ أو دمج بطاقتين مكررتين. البطاقة القديمة تبقى، ويمكن حذفها بعده. خذ نسخة احتياطية قبله.</summary>
public interface ICardMovementService
{
    /// <summary>المستندات تُختار بتاريخها، وتنتقل كل قيودها معها. Guid.Empty في الأنماط للقيود التي لا مستند لها.</summary>
    Task<CardMovementsResult> MoveAccountAsync(CardMovementsRequest request, CancellationToken ct = default);

    /// <summary>ينقل الأقلام بكمياتها وقيمها، ثم يعيد حساب المخزون وتوليد القيود.</summary>
    Task<CardMovementsResult> MoveMaterialAsync(CardMovementsRequest request, CancellationToken ct = default);

    Task<CardMovementsResult> MoveStoreAsync(CardMovementsRequest request, CancellationToken ct = default);
}
