namespace AlMamoun.Domain.Settings.Customization;

/// <summary>لوحة في العرض الدوري. الجدول: DesktopSchedulePanels000</summary>
public class DesktopSchedulePanel : Entity
{
    public Guid ParentId { get; private set; }  // ParentGuid
    public int Order { get; private set; }  // PanelOrder
    public string Name { get; private set; } = string.Empty;  // PanelName

    private DesktopSchedulePanel() { }

    internal DesktopSchedulePanel(Guid parentId, int order, string name)
    {
        ParentId = parentId;
        Order = order;
        Name = NotBlank(name, Name, 200);
    }
}
