using ReactiveUI;
using System.Collections.ObjectModel;
using System.Reactive;

namespace DivinationSharp.ViewModels;

/// <summary>
/// 主窗口 ViewModel
/// </summary>
public class MainWindowViewModel : ViewModelBase
{
    private ViewModelBase? _currentPage;
    private string _selectedMenuItem = "每日运势";

    /// <summary>
    /// 当前页面
    /// </summary>
    public ViewModelBase? CurrentPage
    {
        get => _currentPage;
        set => this.RaiseAndSetIfChanged(ref _currentPage, value);
    }

    /// <summary>
    /// 选中的菜单项
    /// </summary>
    public string SelectedMenuItem
    {
        get => _selectedMenuItem;
        set
        {
            this.RaiseAndSetIfChanged(ref _selectedMenuItem, value);
            NavigateTo(value);
        }
    }

    /// <summary>
    /// 菜单项列表
    /// </summary>
    public ObservableCollection<string> MenuItems { get; } = new()
    {
        "每日运势",
        "八字算命",
        "塔罗占卜",
        "星座运势",
        "易经占卜",
        "计算型占卜"
    };

    /// <summary>
    /// 页面 ViewModels
    /// </summary>
    public DailyFortuneViewModel DailyFortuneViewModel { get; }
    public BaziViewModel BaziViewModel { get; }
    public TarotViewModel TarotViewModel { get; }
    public ZodiacViewModel ZodiacViewModel { get; }
    public IChingViewModel IChingViewModel { get; }
    public ComputationalDivinationViewModel ComputationalDivinationViewModel { get; }

    public MainWindowViewModel(
        DailyFortuneViewModel dailyFortuneViewModel,
        BaziViewModel baziViewModel,
        TarotViewModel tarotViewModel,
        ZodiacViewModel zodiacViewModel,
        IChingViewModel iChingViewModel,
        ComputationalDivinationViewModel computationalDivinationViewModel)
    {
        DailyFortuneViewModel = dailyFortuneViewModel;
        BaziViewModel = baziViewModel;
        TarotViewModel = tarotViewModel;
        ZodiacViewModel = zodiacViewModel;
        IChingViewModel = iChingViewModel;
        ComputationalDivinationViewModel = computationalDivinationViewModel;

        // 默认显示每日运势
        CurrentPage = DailyFortuneViewModel;
    }

    private void NavigateTo(string menuItem)
    {
        CurrentPage = menuItem switch
        {
            "每日运势" => DailyFortuneViewModel,
            "八字算命" => BaziViewModel,
            "塔罗占卜" => TarotViewModel,
            "星座运势" => ZodiacViewModel,
            "易经占卜" => IChingViewModel,
            "计算型占卜" => ComputationalDivinationViewModel,
            _ => DailyFortuneViewModel
        };
    }
}
