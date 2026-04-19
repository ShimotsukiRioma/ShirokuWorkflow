namespace ShirokuWorkflow.Models;

public class DashboardWidgetItem
{
    public string ModuleKey { get; }
    public string Title { get; }
    public string Icon { get; }
    public object WidgetViewModel { get; }

    public DashboardWidgetItem(string moduleKey, string title, string icon, object widgetViewModel)
    {
        ModuleKey = moduleKey;
        Title = title;
        Icon = icon;
        WidgetViewModel = widgetViewModel;
    }
}