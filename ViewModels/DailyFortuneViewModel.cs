using DivinationSharp.Models;
using DivinationSharp.Services;
using ReactiveUI;
using System;
using System.Reactive;
using System.Threading.Tasks;

namespace DivinationSharp.ViewModels;

/// <summary>
/// 每日运势 ViewModel
/// </summary>
public class DailyFortuneViewModel : ViewModelBase
{
    private readonly IZodiacService _zodiacService;
    private readonly ITarotService _tarotService;

    private string _fortuneText = string.Empty;
    private string _tarotCardName = string.Empty;
    private string _tarotCardPosition = string.Empty;
    private string _tarotKeywords = string.Empty;
    private string _tarotMeaning = string.Empty;
    private string _zodiacName = string.Empty;
    private string _luckyNumbers = string.Empty;
    private string _luckyColor = string.Empty;
    private string _luckyDirection = string.Empty;
    private string _starRating = string.Empty;
    private bool _isLoading;

    public string FortuneText
    {
        get => _fortuneText;
        set => this.RaiseAndSetIfChanged(ref _fortuneText, value);
    }

    public string TarotCardName
    {
        get => _tarotCardName;
        set => this.RaiseAndSetIfChanged(ref _tarotCardName, value);
    }

    public string TarotCardPosition
    {
        get => _tarotCardPosition;
        set => this.RaiseAndSetIfChanged(ref _tarotCardPosition, value);
    }

    public string TarotKeywords
    {
        get => _tarotKeywords;
        set => this.RaiseAndSetIfChanged(ref _tarotKeywords, value);
    }

    public string TarotMeaning
    {
        get => _tarotMeaning;
        set => this.RaiseAndSetIfChanged(ref _tarotMeaning, value);
    }

    public string ZodiacName
    {
        get => _zodiacName;
        set => this.RaiseAndSetIfChanged(ref _zodiacName, value);
    }

    public string LuckyNumbers
    {
        get => _luckyNumbers;
        set => this.RaiseAndSetIfChanged(ref _luckyNumbers, value);
    }

    public string LuckyColor
    {
        get => _luckyColor;
        set => this.RaiseAndSetIfChanged(ref _luckyColor, value);
    }

    public string LuckyDirection
    {
        get => _luckyDirection;
        set => this.RaiseAndSetIfChanged(ref _luckyDirection, value);
    }

    public string StarRating
    {
        get => _starRating;
        set => this.RaiseAndSetIfChanged(ref _starRating, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => this.RaiseAndSetIfChanged(ref _isLoading, value);
    }

    public ReactiveCommand<Unit, Unit> RefreshCommand { get; }

    public DailyFortuneViewModel(IZodiacService zodiacService, ITarotService tarotService)
    {
        _zodiacService = zodiacService;
        _tarotService = tarotService;

        RefreshCommand = ReactiveCommand.CreateFromTask(RefreshFortuneAsync);

        // 初始加载
        Task.Run(RefreshFortuneAsync);
    }

    private async Task RefreshFortuneAsync()
    {
        IsLoading = true;

        try
        {
            await Task.Delay(100); // 快速加载

            var today = DateTime.Now;
            var sign = _zodiacService.GetZodiacSign(today);
            var card = _tarotService.DrawCard();

            ZodiacName = sign.Name;
            TarotCardName = card.Name;
            TarotCardPosition = card.IsUpright ? "正位" : "逆位";
            TarotKeywords = card.Keywords;
            TarotMeaning = card.GetCurrentMeaning();

            // 解析运势文本
            var fortune = _zodiacService.GetDailyFortune(sign);
            ParseFortune(fortune);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void ParseFortune(string fortune)
    {
        var lines = fortune.Split('\n');
        foreach (var line in lines)
        {
            if (line.Contains("幸运数字"))
                LuckyNumbers = line.Replace("幸运数字：", "").Trim();
            else if (line.Contains("幸运颜色"))
                LuckyColor = line.Replace("幸运颜色：", "").Trim();
            else if (line.Contains("幸运方位"))
                LuckyDirection = line.Replace("幸运方位：", "").Trim();
            else if (line.Contains("综合运势"))
                StarRating = line.Replace("综合运势：", "").Trim();
            else if (line.Contains("运势详解"))
                FortuneText = line.Replace("运势详解：", "").Trim();
        }
    }
}
