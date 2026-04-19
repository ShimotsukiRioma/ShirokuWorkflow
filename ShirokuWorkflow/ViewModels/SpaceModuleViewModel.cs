using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShirokuWorkflow.Models;
using ShirokuWorkflow.Services;

namespace ShirokuWorkflow.ViewModels;

public partial class SpaceModuleViewModel : ObservableObject
{
    private readonly DispatcherTimer _timer;
    private readonly Random _random = new();

    private readonly string? _userName = null;
    private int _lastGreetingPeriod = -1;

    public ObservableCollection<ModuleDefinition> Modules { get; }

    public ObservableCollection<DashboardWidgetItem> FreeWidgets { get; } = new();
    public ObservableCollection<ModuleDefinition> AvailableWidgetModules { get; } = new();

    [ObservableProperty]
    private string greetingText = string.Empty;

    [ObservableProperty]
    private string currentTimeText = string.Empty;

    [ObservableProperty]
    private string currentDateText = string.Empty;

    [ObservableProperty]
    private string currentLunarText = string.Empty;

    [ObservableProperty]
    private bool isWidgetPickerOpen;

    public bool HasAnyWidget => FreeWidgets.Count > 0;
    public bool CanAddWidget => AvailableWidgetModules.Count > 0;

    public int AddedWidgetCount => FreeWidgets.Count;
    public int AvailableWidgetCount => AvailableWidgetModules.Count;

    public string DashboardHint =>
        HasAnyWidget
            ? $"已挂载 {AddedWidgetCount} 个模块内容，还可添加 {AvailableWidgetCount} 个。"
            : "还没有模块内容，点击右上角 + 添加一个。";

    public SpaceModuleViewModel(ObservableCollection<ModuleDefinition> modules)
    {
        Modules = modules;

        FreeWidgets.CollectionChanged += (_, _) => RefreshWidgetState();

        RefreshWidgetState();
        UpdateTimeAndDate(forceGreetingRefresh: true);

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += (_, _) => UpdateTimeAndDate(forceGreetingRefresh: false);
        _timer.Start();
    }

    [RelayCommand]
    private void OpenWidgetPicker()
    {
        if (!CanAddWidget)
            return;

        IsWidgetPickerOpen = true;
    }

    [RelayCommand]
    private void CloseWidgetPicker()
    {
        IsWidgetPickerOpen = false;
    }

    [RelayCommand]
    private void AddWidget(ModuleDefinition? module)
    {
        if (module is null || module.WidgetViewModelFactory is null)
            return;

        if (FreeWidgets.Any(x => x.ModuleKey == module.Key))
            return;

        FreeWidgets.Add(new DashboardWidgetItem(
            module.Key,
            module.Title,
            module.Icon,
            module.WidgetViewModelFactory()));

        IsWidgetPickerOpen = false;
    }

    [RelayCommand]
    private void RemoveWidget(DashboardWidgetItem? item)
    {
        if (item is null)
            return;

        FreeWidgets.Remove(item);
    }

    private void RefreshWidgetState()
    {
        AvailableWidgetModules.Clear();

        foreach (var module in Modules)
        {
            if (!module.HasWidget)
                continue;

            if (FreeWidgets.Any(x => x.ModuleKey == module.Key))
                continue;

            AvailableWidgetModules.Add(module);
        }

        OnPropertyChanged(nameof(HasAnyWidget));
        OnPropertyChanged(nameof(CanAddWidget));
        OnPropertyChanged(nameof(AddedWidgetCount));
        OnPropertyChanged(nameof(AvailableWidgetCount));
        OnPropertyChanged(nameof(DashboardHint));

        if (!CanAddWidget)
        {
            IsWidgetPickerOpen = false;
        }
    }

    private void UpdateTimeAndDate(bool forceGreetingRefresh)
    {
        var now = DateTime.Now;

        CurrentTimeText = now.ToString("HH:mm:ss");
        CurrentDateText = $"{now:yyyy/MM/dd}  {GetWeekdayText(now.DayOfWeek)}";
        CurrentLunarText = GetLunarText(now);

        var currentPeriod = GetGreetingPeriod(now.Hour);
        if (forceGreetingRefresh || currentPeriod != _lastGreetingPeriod)
        {
            GreetingText = BuildGreetingText(currentPeriod);
            _lastGreetingPeriod = currentPeriod;
        }
    }

    private string BuildGreetingText(int period)
    {
        string[] options = period switch
        {
            0 => new[]
            {
                "凌晨好",
                "夜还很深",
                "这个时刻很安静"
            },
            1 => new[]
            {
                "早上好",
                "新的一天开始了",
                "今天也适合推进一点点"
            },
            2 => new[]
            {
                "下午好",
                "把节奏接回来吧",
                "现在正适合继续推进"
            },
            _ => new[]
            {
                "晚上好",
                "欢迎回到 Space",
                "今晚也适合专注一会儿"
            }
        };

        var selected = options[_random.Next(options.Length)];

        return string.IsNullOrWhiteSpace(_userName)
            ? selected
            : $"{selected}，{_userName}";
    }

    private static int GetGreetingPeriod(int hour)
    {
        if (hour < 5) return 0;
        if (hour < 12) return 1;
        if (hour < 18) return 2;
        return 3;
    }

    private static string GetWeekdayText(DayOfWeek dayOfWeek)
    {
        return dayOfWeek switch
        {
            DayOfWeek.Monday => "星期一",
            DayOfWeek.Tuesday => "星期二",
            DayOfWeek.Wednesday => "星期三",
            DayOfWeek.Thursday => "星期四",
            DayOfWeek.Friday => "星期五",
            DayOfWeek.Saturday => "星期六",
            _ => "星期日"
        };
    }

    private static string GetLunarText(DateTime date)
    {
        var calendar = new ChineseLunisolarCalendar();

        int lunarMonth = calendar.GetMonth(date);
        int lunarDay = calendar.GetDayOfMonth(date);

        int leapMonth = calendar.GetLeapMonth(calendar.GetYear(date));
        bool isLeapMonth = false;

        if (leapMonth > 0)
        {
            if (lunarMonth == leapMonth)
            {
                isLeapMonth = true;
                lunarMonth--;
            }
            else if (lunarMonth > leapMonth)
            {
                lunarMonth--;
            }
        }

        string[] monthNames =
        {
            "", "正月", "二月", "三月", "四月", "五月", "六月",
            "七月", "八月", "九月", "十月", "冬月", "腊月"
        };

        string[] dayNames =
        {
            "", "初一", "初二", "初三", "初四", "初五", "初六", "初七", "初八", "初九", "初十",
            "十一", "十二", "十三", "十四", "十五", "十六", "十七", "十八", "十九", "二十",
            "廿一", "廿二", "廿三", "廿四", "廿五", "廿六", "廿七", "廿八", "廿九", "三十"
        };

        string leapText = isLeapMonth ? "闰" : "";
        return $"农历 {leapText}{monthNames[lunarMonth]}{dayNames[lunarDay]}";
    }
}