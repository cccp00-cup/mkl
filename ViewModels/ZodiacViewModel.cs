using DivinationSharp.Models;
using DivinationSharp.Services;
using ReactiveUI;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Threading.Tasks;

namespace DivinationSharp.ViewModels;

public class ZodiacViewModel : ViewModelBase
{
    private readonly IZodiacService _zodiacService;

    private ZodiacSign? _selectedZodiac;
    private int _loveScore;
    private int _careerScore;
    private int _wealthScore;
    private int _healthScore;
    private string _fortuneDescription = string.Empty;
    private bool _isLoading;

    public ObservableCollection<ZodiacSign> ZodiacSigns { get; } = new();

    public ZodiacSign? SelectedZodiac
    {
        get => _selectedZodiac;
        set
        {
            this.RaiseAndSetIfChanged(ref _selectedZodiac, value);
            if (value != null)
            {
                CalculateFortuneAsync();
            }
        }
    }

    public int LoveScore
    {
        get => _loveScore;
        set => this.RaiseAndSetIfChanged(ref _loveScore, value);
    }

    public int CareerScore
    {
        get => _careerScore;
        set => this.RaiseAndSetIfChanged(ref _careerScore, value);
    }

    public int WealthScore
    {
        get => _wealthScore;
        set => this.RaiseAndSetIfChanged(ref _wealthScore, value);
    }

    public int HealthScore
    {
        get => _healthScore;
        set => this.RaiseAndSetIfChanged(ref _healthScore, value);
    }

    public string FortuneDescription
    {
        get => _fortuneDescription;
        set => this.RaiseAndSetIfChanged(ref _fortuneDescription, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => this.RaiseAndSetIfChanged(ref _isLoading, value);
    }

    public ReactiveCommand<Unit, Unit> RefreshCommand { get; }

    public ZodiacViewModel(IZodiacService zodiacService)
    {
        _zodiacService = zodiacService;
        RefreshCommand = ReactiveCommand.CreateFromTask(CalculateFortuneAsync);

        LoadZodiacSigns();
    }

    private void LoadZodiacSigns()
    {
        var signs = _zodiacService.GetAllZodiacSigns();
        foreach (var sign in signs)
        {
            ZodiacSigns.Add(sign);
        }

        SelectedZodiac = ZodiacSigns.FirstOrDefault();
    }

    private async Task CalculateFortuneAsync()
    {
        if (SelectedZodiac == null) return;

        IsLoading = true;

        try
        {
            await Task.Delay(100);

            var today = DateTime.Now;
            var fortune = _zodiacService.GetDailyFortune(SelectedZodiac);
            LoveScore = 75;
            CareerScore = 80;
            WealthScore = 70;
            HealthScore = 85;

            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"今日{SelectedZodiac.Name}运势分析：");
            sb.AppendLine();
            sb.AppendLine($"爱情运势：{GetScoreDescription(LoveScore)}");
            sb.AppendLine($"事业运势：{GetScoreDescription(CareerScore)}");
            sb.AppendLine($"财富运势：{GetScoreDescription(WealthScore)}");
            sb.AppendLine($"健康运势：{GetScoreDescription(HealthScore)}");
            sb.AppendLine();
            sb.AppendLine($"综合建议：");
            sb.AppendLine(GetOverallAdvice());

            FortuneDescription = sb.ToString();
        }
        finally
        {
            IsLoading = false;
        }
    }

    private static string GetScoreDescription(int score)
    {
        return score switch
        {
            >= 90 => "大吉",
            >= 80 => "吉",
            >= 70 => "中吉",
            >= 60 => "小吉",
            >= 50 => "平",
            >= 40 => "小凶",
            >= 30 => "凶",
            _ => "大凶"
        };
    }

    private string GetOverallAdvice()
    {
        var avgScore = (LoveScore + CareerScore + WealthScore + HealthScore) / 4;
        return avgScore switch
        {
            >= 80 => "今日运势极佳，适合开展重要事务，把握机会！",
            >= 60 => "今日运势良好，可以稳步推进计划。",
            >= 40 => "今日运势平稳，宜守不宜攻，谨慎行事。",
            _ => "今日运势较低，建议低调行事，避免重大决策。"
        };
    }
}
