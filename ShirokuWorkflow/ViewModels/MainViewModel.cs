using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using ShirokuWorkflow.Services;

namespace ShirokuWorkflow.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public ObservableCollection<ModuleDefinition> Modules { get; } = new();

    [ObservableProperty]
    private ModuleDefinition? selectedModule;

    [ObservableProperty]
    private object? currentViewModel;

    public MainViewModel()
    {
        Modules.Add(new ModuleDefinition(
            "space",
            "Space",
            "☕",
            () => new SpaceModuleViewModel(Modules)));

        Modules.Add(new ModuleDefinition(
            "listee",
            "Listee",
            "📝",
            () => new ListeeModuleViewModel(),
            () => new ListeeWidgetViewModel()));

        Modules.Add(new ModuleDefinition(
            "timeon",
            "TimeOn",
            "⏳",
            () => new TimeOnModuleViewModel(),
            () => new TimeOnWidgetViewModel()));

        SelectedModule = Modules[0];
    }

    partial void OnSelectedModuleChanged(ModuleDefinition? value)
    {
        CurrentViewModel = value?.ModuleViewModelFactory();
    }
}