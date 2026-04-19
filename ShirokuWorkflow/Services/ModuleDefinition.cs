using System;

namespace ShirokuWorkflow.Services;

public class ModuleDefinition
{
    public string Key { get; }
    public string Title { get; }
    public string Icon { get; }

    public Func<object> ModuleViewModelFactory { get; }
    public Func<object>? WidgetViewModelFactory { get; }

    public bool HasWidget => WidgetViewModelFactory is not null;

    public ModuleDefinition(
        string key,
        string title,
        string icon,
        Func<object> moduleViewModelFactory,
        Func<object>? widgetViewModelFactory = null)
    {
        Key = key;
        Title = title;
        Icon = icon;
        ModuleViewModelFactory = moduleViewModelFactory;
        WidgetViewModelFactory = widgetViewModelFactory;
    }
}