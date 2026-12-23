namespace AlMamoun.Domain.Manufacturing.Forms;

/// <summary>مادة بديلة في نموذج تصنيع. الجدول: AltMat000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class FormAlternativeMaterial : AggregateRoot
{
    public Guid AlternativeMaterialId { get; private set; }  // AltMatGuid
    public Guid MaterialId { get; private set; }  // MatGuid
    public Guid FormId { get; private set; }  // FormGuid

    private FormAlternativeMaterial() { }

    public FormAlternativeMaterial(Guid formId, Guid materialId, Guid alternativeMaterialId)
    {
        FormId = NotEmpty(formId);
        MaterialId = NotEmpty(materialId);
        AlternativeMaterialId = NotEmpty(alternativeMaterialId);
    }
}
