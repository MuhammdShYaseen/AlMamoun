namespace AlMamoun.Domain.Common;

/// <summary>
/// كيان يُقرأ ويُحفظ مباشرة عبر IRepository.
/// الكيانات التابعة (أسطر القيد، أقلام الفاتورة...) ترث من Entity فقط، ولا يوصل إليها إلا عبر صاحبها.
/// </summary>
public abstract class AggregateRoot : Entity;
