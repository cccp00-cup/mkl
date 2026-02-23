using DivinationSharp.Models;
using DivinationSharp.Services;
using ReactiveUI;
using System.Reactive;
using System.Threading.Tasks;

namespace DivinationSharp.ViewModels;

/// <summary>
/// 易经占卜 ViewModel
/// </summary>
public class IChingViewModel : ViewModelBase
{
    private readonly IIChingService _iChingService;

    private string _hexagramName = string.Empty;
    private string _hexagramSymbol = string.Empty;
    private string _hexagramText = string.Empty;
    private string _hexagramMeaning = string.Empty;
    private string _hexagramFortune = string.Empty;
    private string _upperTrigram = string.Empty;
    private string _lowerTrigram = string.Empty;
    private bool _isLoading;
    private bool _hasResult;
    private bool _showChangingHexagram;

    public string HexagramName
    {
        get => _hexagramName;
        set => this.RaiseAndSetIfChanged(ref _hexagramName, value);
    }

    public string HexagramSymbol
    {
        get => _hexagramSymbol;
        set => this.RaiseAndSetIfChanged(ref _hexagramSymbol, value);
    }

    public string HexagramText
    {
        get => _hexagramText;
        set => this.RaiseAndSetIfChanged(ref _hexagramText, value);
    }

    public string HexagramMeaning
    {
        get => _hexagramMeaning;
        set => this.RaiseAndSetIfChanged(ref _hexagramMeaning, value);
    }

    public string HexagramFortune
    {
        get => _hexagramFortune;
        set => this.RaiseAndSetIfChanged(ref _hexagramFortune, value);
    }

    public string UpperTrigram
    {
        get => _upperTrigram;
        set => this.RaiseAndSetIfChanged(ref _upperTrigram, value);
    }

    public string LowerTrigram
    {
        get => _lowerTrigram;
        set => this.RaiseAndSetIfChanged(ref _lowerTrigram, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => this.RaiseAndSetIfChanged(ref _isLoading, value);
    }

    public bool HasResult
    {
        get => _hasResult;
        set => this.RaiseAndSetIfChanged(ref _hasResult, value);
    }

    public bool ShowChangingHexagram
    {
        get => _showChangingHexagram;
        set => this.RaiseAndSetIfChanged(ref _showChangingHexagram, value);
    }

    // 变卦属性
    public string? ChangingHexagramName { get; set; }
    public string? ChangingHexagramSymbol { get; set; }
    public string? ChangingHexagramText { get; set; }
    public string? ChangingHexagramMeaning { get; set; }
    public string? ChangingHexagramFortune { get; set; }

    public ReactiveCommand<Unit, Unit> CastHexagramCommand { get; }
    public ReactiveCommand<Unit, Unit> ShowChangingCommand { get; }

    public IChingViewModel(IIChingService iChingService)
    {
        _iChingService = iChingService;
        CastHexagramCommand = ReactiveCommand.CreateFromTask(CastHexagramAsync);
        ShowChangingCommand = ReactiveCommand.CreateFromTask(ShowChangingAsync);
    }

    private async Task CastHexagramAsync()
    {
        IsLoading = true;
        HasResult = false;
        ShowChangingHexagram = false;

        try
        {
            await Task.Delay(200); // 模拟投掷铜钱动画

            var hexagram = _iChingService.CastHexagram();

            HexagramName = $"第{hexagram.Number}卦 {hexagram.Name}";
            HexagramSymbol = hexagram.Symbol;
            HexagramText = hexagram.Text;
            HexagramMeaning = hexagram.Meaning;
            HexagramFortune = hexagram.Fortune;
            UpperTrigram = $"上卦：{hexagram.UpperTrigram}";
            LowerTrigram = $"下卦：{hexagram.LowerTrigram}";

            // 预计算变卦
            var changing = _iChingService.GetChangingHexagram(hexagram);
            ChangingHexagramName = $"第{changing.Number}卦 {changing.Name}";
            ChangingHexagramSymbol = changing.Symbol;
            ChangingHexagramText = changing.Text;
            ChangingHexagramMeaning = changing.Meaning;
            ChangingHexagramFortune = changing.Fortune;

            HasResult = true;
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task ShowChangingAsync()
    {
        ShowChangingHexagram = true;
        await Task.CompletedTask;
    }
}
