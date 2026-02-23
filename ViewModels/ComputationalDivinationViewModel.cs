using DivinationSharp.Models;
using DivinationSharp.Services;
using ReactiveUI;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Threading.Tasks;

namespace DivinationSharp.ViewModels;

public class ComputationalDivinationViewModel : ViewModelBase
{
    private readonly IComputationalDivinationService _computationalService;
    private readonly IIChingService _iChingService;
    private readonly ITarotService _tarotService;
    private readonly IZodiacService _zodiacService;

    private string _query = string.Empty;
    private string _result = string.Empty;
    private bool _isLoading;
    private bool _hasResult;
    private int _selectedMethod = 0;

    private string _hexagramName = string.Empty;
    private string _hexagramSymbol = string.Empty;
    private string _hexagramText = string.Empty;
    private string _hexagramMeaning = string.Empty;

    public ObservableCollection<TarotCardViewModel> TarotCards { get; } = new();
    private string _fortuneResult = string.Empty;

    public string Query
    {
        get => _query;
        set => this.RaiseAndSetIfChanged(ref _query, value);
    }

    public string Result
    {
        get => _result;
        set => this.RaiseAndSetIfChanged(ref _result, value);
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

    public int SelectedMethod
    {
        get => _selectedMethod;
        set => this.RaiseAndSetIfChanged(ref _selectedMethod, value);
    }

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

    public string FortuneResult
    {
        get => _fortuneResult;
        set => this.RaiseAndSetIfChanged(ref _fortuneResult, value);
    }

    public ObservableCollection<string> Methods { get; } = new();

    public ReactiveCommand<Unit, Unit> DivinateCommand { get; }

    public ComputationalDivinationViewModel(
        IComputationalDivinationService computationalService,
        IIChingService iChingService,
        ITarotService tarotService,
        IZodiacService zodiacService)
    {
        _computationalService = computationalService;
        _iChingService = iChingService;
        _tarotService = tarotService;
        _zodiacService = zodiacService;

        Methods.Add("易经六爻 - 计算推演");
        Methods.Add("塔罗牌阵 - 计算抽取");
        Methods.Add("星座运势 - 计算分析");
        Methods.Add("综合运势 - 计算评估");

        DivinateCommand = ReactiveCommand.CreateFromTask(DivinateAsync);
    }

    private async Task DivinateAsync()
    {
        if (string.IsNullOrWhiteSpace(Query))
        {
            Result = "请输入占卜问题";
            return;
        }

        IsLoading = true;
        HasResult = false;
        ClearResults();

        try
        {
            await Task.Delay(100);

            var now = DateTime.Now;

            switch (SelectedMethod)
            {
                case 0:
                    await PerformIChingDivination(now);
                    break;
                case 1:
                    await PerformTarotDivination(now);
                    break;
                case 2:
                    await PerformZodiacDivination(now);
                    break;
                case 3:
                    await PerformOverallDivination(now);
                    break;
            }

            HasResult = true;
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task PerformIChingDivination(DateTime time)
    {
        var hexagramNumber = _computationalService.ComputeIChingHexagram(Query, time);
        var changingLine = _computationalService.ComputeChangingLine(Query, time);
        var sixLines = _computationalService.ComputeSixLines(Query, time);

        var hexagram = _iChingService.GetHexagram(hexagramNumber);

        if (hexagram != null)
        {
            HexagramName = hexagram.Name;
            HexagramSymbol = hexagram.Symbol;
            HexagramText = hexagram.Text;
            HexagramMeaning = hexagram.Meaning;

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("=== 计算型易经占卜 ===");
            sb.AppendLine();
            sb.AppendLine($"占卜问题: {Query}");
            sb.AppendLine($"计算时间: {time:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine();
            sb.AppendLine($"卦象编号: {hexagramNumber}");
            sb.AppendLine($"卦名: {hexagram.Name}");
            sb.AppendLine($"卦象: {hexagram.Symbol}");
            sb.AppendLine($"上卦: {hexagram.UpperTrigram} | 下卦: {hexagram.LowerTrigram}");
            sb.AppendLine();
            sb.AppendLine($"卦辞: {hexagram.Text}");
            sb.AppendLine();
            sb.AppendLine($"卦象解释: {hexagram.Meaning}");
            sb.AppendLine();
            sb.AppendLine($"动爻: 第 {changingLine} 爻");
            sb.AppendLine();
            sb.AppendLine($"六爻数值: {string.Join(", ", sixLines)}");
            sb.AppendLine("(6=老阴, 7=少阳, 8=少阴, 9=老阳)");
            sb.AppendLine();
            sb.AppendLine($"运势解读:");
            sb.AppendLine($"  {hexagram.Fortune}");

            Result = sb.ToString();
        }
        else
        {
            Result = $"计算得到卦象编号: {hexagramNumber}";
        }
    }

    private async Task PerformTarotDivination(DateTime time)
    {
        TarotCards.Clear();
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("=== 计算型塔罗占卜 ===");
        sb.AppendLine();
        sb.AppendLine($"占卜问题: {Query}");
        sb.AppendLine($"计算时间: {time:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine();

        var positions = new[] { "过去", "现在", "未来" };
        var allCards = _tarotService.GetAllCards();

        for (int i = 0; i < 3; i++)
        {
            var cardIndex = _computationalService.ComputeTarotCard(Query, time, i);
            var isUpright = _computationalService.ComputeTarotUpright(Query, time, i);

            var card = allCards[cardIndex];
            var drawnCard = new TarotCard
            {
                Number = card.Number,
                Name = card.Name,
                Keywords = card.Keywords,
                Element = card.Element,
                Planet = card.Planet,
                HebrewLetter = card.HebrewLetter,
                Archetype = card.Archetype,
                UprightMeaning = card.UprightMeaning,
                ReversedMeaning = card.ReversedMeaning,
                LoveReading = card.LoveReading,
                CareerReading = card.CareerReading,
                WealthReading = card.WealthReading,
                HealthReading = card.HealthReading,
                Advice = card.Advice,
                IsUpright = isUpright
            };

            TarotCards.Add(new TarotCardViewModel
            {
                Name = drawnCard.Name,
                Position = positions[i],
                IsUpright = drawnCard.IsUpright,
                Keywords = drawnCard.Keywords,
                Meaning = drawnCard.GetCurrentMeaning(),
                Element = drawnCard.Element,
                Planet = drawnCard.Planet,
                Archetype = drawnCard.Archetype,
                Advice = drawnCard.Advice,
                DomainReading = drawnCard.GetCurrentMeaning()
            });

            sb.AppendLine($"[{positions[i]}] {drawnCard.Name} {(drawnCard.IsUpright ? "(正位)" : "(逆位)")}");
            sb.AppendLine($"  关键词: {drawnCard.Keywords}");
            sb.AppendLine($"  含义: {drawnCard.GetCurrentMeaning()}");
            sb.AppendLine();
        }

        var luckyNumbers = _computationalService.ComputeLuckyNumbers(Query, time, 3);
        var luckyColor = _computationalService.ComputeLuckyColor(Query, time);
        var luckyDirection = _computationalService.ComputeLuckyDirection(Query, time);

        sb.AppendLine($"幸运数字: {string.Join(", ", luckyNumbers)}");
        sb.AppendLine($"幸运颜色: {luckyColor}");
        sb.AppendLine($"幸运方位: {luckyDirection}");

        Result = sb.ToString();
    }

    private async Task PerformZodiacDivination(DateTime time)
    {
        var zodiacIndex = Math.Abs(_computationalService.ComputeIChingHexagram(Query, time)) % 12;
        var allSigns = _zodiacService.GetAllZodiacSigns();
        var selectedSign = allSigns[zodiacIndex];

        var loveScore = _computationalService.ComputeFortuneScore(selectedSign.Name, "爱情", time);
        var careerScore = _computationalService.ComputeFortuneScore(selectedSign.Name, "事业", time);
        var wealthScore = _computationalService.ComputeFortuneScore(selectedSign.Name, "财富", time);
        var healthScore = _computationalService.ComputeFortuneScore(selectedSign.Name, "健康", time);

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("=== 计算型星座运势 ===");
        sb.AppendLine();
        sb.AppendLine($"占卜问题: {Query}");
        sb.AppendLine($"计算时间: {time:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine();
        sb.AppendLine($"计算得出星座: {selectedSign.Name}");
        sb.AppendLine($"日期范围: {selectedSign.StartDate:MM月dd日} - {selectedSign.EndDate:MM月dd日}");
        sb.AppendLine($"元素: {selectedSign.Element} | 守护星: {selectedSign.RulingPlanet}");
        sb.AppendLine();
        sb.AppendLine($"今日运势评分:");
        sb.AppendLine($"  爱情: {loveScore}/100 {GetScoreStars(loveScore)}");
        sb.AppendLine($"  事业: {careerScore}/100 {GetScoreStars(careerScore)}");
        sb.AppendLine($"  财富: {wealthScore}/100 {GetScoreStars(wealthScore)}");
        sb.AppendLine($"  健康: {healthScore}/100 {GetScoreStars(healthScore)}");
        sb.AppendLine();

        var luckyNumbers = _computationalService.ComputeLuckyNumbers(Query, time, 3);
        var luckyColor = _computationalService.ComputeLuckyColor(Query, time);
        var luckyDirection = _computationalService.ComputeLuckyDirection(Query, time);

        sb.AppendLine($"幸运数字: {string.Join(", ", luckyNumbers)}");
        sb.AppendLine($"幸运颜色: {luckyColor}");
        sb.AppendLine($"幸运方位: {luckyDirection}");

        Result = sb.ToString();
    }

    private async Task PerformOverallDivination(DateTime time)
    {
        var fortuneIndex = _computationalService.ComputeOverallFortuneIndex(Query, time.Date);
        var fiveElements = _computationalService.ComputeFiveElementsStrength(Query, time);

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("=== 综合运势计算评估 ===");
        sb.AppendLine();
        sb.AppendLine($"占卜问题: {Query}");
        sb.AppendLine($"计算时间: {time:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine();
        sb.AppendLine($"综合运势指数: {fortuneIndex:F1}/100.0");
        sb.AppendLine($"运势等级: {GetFortuneLevel(fortuneIndex)}");
        sb.AppendLine();
        sb.AppendLine($"五行能量分析:");
        foreach (var element in fiveElements.OrderByDescending(x => x.Value))
        {
            sb.AppendLine($"  {element.Key}: {element.Value}/100 {GetProgressBar(element.Value)}");
        }
        sb.AppendLine();

        var luckyNumbers = _computationalService.ComputeLuckyNumbers(Query, time, 5);
        var luckyColor = _computationalService.ComputeLuckyColor(Query, time);
        var luckyDirection = _computationalService.ComputeLuckyDirection(Query, time);

        sb.AppendLine($"今日幸运信息:");
        sb.AppendLine($"  幸运数字: {string.Join(", ", luckyNumbers)}");
        sb.AppendLine($"  幸运颜色: {luckyColor}");
        sb.AppendLine($"  幸运方位: {luckyDirection}");
        sb.AppendLine();

        sb.AppendLine($"建议:");
        if (fortuneIndex >= 80)
            sb.AppendLine("  今日运势极佳，适合开展重要事务，把握机会！");
        else if (fortuneIndex >= 60)
            sb.AppendLine("  今日运势良好，可以稳步推进计划。");
        else if (fortuneIndex >= 40)
            sb.AppendLine("  今日运势平稳，宜守不宜攻，谨慎行事。");
        else
            sb.AppendLine("  今日运势较低，建议低调行事，避免重大决策。");

        Result = sb.ToString();
    }

    private void ClearResults()
    {
        HexagramName = string.Empty;
        HexagramSymbol = string.Empty;
        HexagramText = string.Empty;
        HexagramMeaning = string.Empty;
        TarotCards.Clear();
        FortuneResult = string.Empty;
    }

    private static string GetScoreStars(int score)
    {
        var stars = score / 20;
        return new string('★', stars) + new string('☆', 5 - stars);
    }

    private static string GetProgressBar(int value)
    {
        var filled = value / 10;
        return "[" + new string('█', filled) + new string('░', 10 - filled) + "]";
    }

    private static string GetFortuneLevel(double index)
    {
        return index switch
        {
            >= 90 => "大吉",
            >= 80 => "吉",
            >= 70 => "中吉",
            >= 60 => "小吉",
            >= 50 => "平",
            >= 40 => "小凶",
            >= 30 => "凶",
            >= 20 => "大凶",
            _ => "极凶"
        };
    }
}
