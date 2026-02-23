using DivinationSharp.Models;
using DivinationSharp.Services;
using ReactiveUI;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Threading.Tasks;

namespace DivinationSharp.ViewModels;

public class TarotViewModel : ViewModelBase
{
    private readonly ITarotService _tarotService;

    private int _selectedSpread = 1;
    private string _readingResult = string.Empty;
    private bool _isLoading;
    private bool _hasResult;
    private string _selectedDomain = "综合";

    public int SelectedSpread
    {
        get => _selectedSpread;
        set => this.RaiseAndSetIfChanged(ref _selectedSpread, value);
    }

    public string ReadingResult
    {
        get => _readingResult;
        set => this.RaiseAndSetIfChanged(ref _readingResult, value);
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

    public string SelectedDomain
    {
        get => _selectedDomain;
        set => this.RaiseAndSetIfChanged(ref _selectedDomain, value);
    }

    public ObservableCollection<string> SpreadTypes { get; } = new();
    public ObservableCollection<string> DomainTypes { get; } = new();
    public ObservableCollection<TarotCardViewModel> Cards { get; } = new();

    public ReactiveCommand<Unit, Unit> DrawCardsCommand { get; }

    public TarotViewModel(ITarotService tarotService)
    {
        _tarotService = tarotService;
        DrawCardsCommand = ReactiveCommand.CreateFromTask(DrawCardsAsync);

        SpreadTypes.Add("单张牌");
        SpreadTypes.Add("三张牌");
        SpreadTypes.Add("凯尔特十字");
        SpreadTypes.Add("关系牌阵");
        SpreadTypes.Add("事业牌阵");

        DomainTypes.Add("综合");
        DomainTypes.Add("爱情");
        DomainTypes.Add("事业");
        DomainTypes.Add("财富");
        DomainTypes.Add("健康");
    }

    private async Task DrawCardsAsync()
    {
        IsLoading = true;
        HasResult = false;
        Cards.Clear();

        try
        {
            await Task.Delay(150);

            var spreadType = SelectedSpread switch
            {
                1 => "单张牌",
                2 => "三张牌",
                3 => "凯尔特十字",
                4 => "关系牌阵",
                5 => "事业牌阵",
                _ => "单张牌"
            };

            int cardCount = spreadType switch
            {
                "单张牌" => 1,
                "三张牌" => 3,
                "凯尔特十字" => 10,
                "关系牌阵" => 5,
                "事业牌阵" => 5,
                _ => 1
            };

            var cards = _tarotService.DrawCards(cardCount);
            var positions = GetPositions(spreadType, cardCount);

            for (int i = 0; i < cards.Length; i++)
            {
                var cardVm = new TarotCardViewModel
                {
                    Name = cards[i].Name,
                    Position = positions[i],
                    IsUpright = cards[i].IsUpright,
                    Keywords = cards[i].Keywords,
                    Meaning = cards[i].GetCurrentMeaning(),
                    Element = cards[i].Element,
                    Planet = cards[i].Planet,
                    Archetype = cards[i].Archetype,
                    Advice = cards[i].Advice
                };

                cardVm.DomainReading = SelectedDomain switch
                {
                    "爱情" => cards[i].LoveReading != null
                        ? (cards[i].IsUpright ? cards[i].LoveReading.Upright : cards[i].LoveReading.Reversed)
                        : cards[i].GetCurrentMeaning(),
                    "事业" => cards[i].CareerReading != null
                        ? (cards[i].IsUpright ? cards[i].CareerReading.Upright : cards[i].CareerReading.Reversed)
                        : cards[i].GetCurrentMeaning(),
                    "财富" => cards[i].WealthReading != null
                        ? (cards[i].IsUpright ? cards[i].WealthReading.Upright : cards[i].WealthReading.Reversed)
                        : cards[i].GetCurrentMeaning(),
                    "健康" => cards[i].HealthReading != null
                        ? (cards[i].IsUpright ? cards[i].HealthReading.Upright : cards[i].HealthReading.Reversed)
                        : cards[i].GetCurrentMeaning(),
                    _ => cards[i].GetCurrentMeaning()
                };

                Cards.Add(cardVm);
            }

            ReadingResult = _tarotService.GetSpreadReading(cards, spreadType);
            HasResult = true;
        }
        finally
        {
            IsLoading = false;
        }
    }

    private static string[] GetPositions(string spreadType, int count)
    {
        return spreadType switch
        {
            "单张牌" => new[] { "当前状况" },
            "三张牌" => new[] { "过去", "现在", "未来" },
            "凯尔特十字" => new[]
            {
                "现状", "阻碍", "过去基础",
                "近期过去", "最好结果", "近期未来",
                "自我状态", "环境影响", "希望/恐惧", "最终结果"
            },
            "关系牌阵" => new[]
            {
                "你的状态", "对方的状态", "关系现状", "关系挑战", "关系潜力"
            },
            "事业牌阵" => new[]
            {
                "当前状况", "你的优势", "面临挑战", "建议行动", "可能结果"
            },
            _ => Enumerable.Range(1, count).Select(i => $"第{i}张牌").ToArray()
        };
    }
}

public class TarotCardViewModel : ViewModelBase
{
    private string _name = string.Empty;
    private string _position = string.Empty;
    private bool _isUpright;
    private string _keywords = string.Empty;
    private string _meaning = string.Empty;
    private string _domainReading = string.Empty;
    private string _element = string.Empty;
    private string _planet = string.Empty;
    private string _archetype = string.Empty;
    private string _advice = string.Empty;

    public string Name
    {
        get => _name;
        set => this.RaiseAndSetIfChanged(ref _name, value);
    }

    public string Position
    {
        get => _position;
        set => this.RaiseAndSetIfChanged(ref _position, value);
    }

    public bool IsUpright
    {
        get => _isUpright;
        set => this.RaiseAndSetIfChanged(ref _isUpright, value);
    }

    public string PositionText => IsUpright ? "正位" : "逆位";

    public string Keywords
    {
        get => _keywords;
        set => this.RaiseAndSetIfChanged(ref _keywords, value);
    }

    public string Meaning
    {
        get => _meaning;
        set => this.RaiseAndSetIfChanged(ref _meaning, value);
    }

    public string DomainReading
    {
        get => _domainReading;
        set => this.RaiseAndSetIfChanged(ref _domainReading, value);
    }

    public string Element
    {
        get => _element;
        set => this.RaiseAndSetIfChanged(ref _element, value);
    }

    public string Planet
    {
        get => _planet;
        set => this.RaiseAndSetIfChanged(ref _planet, value);
    }

    public string Archetype
    {
        get => _archetype;
        set => this.RaiseAndSetIfChanged(ref _archetype, value);
    }

    public string Advice
    {
        get => _advice;
        set => this.RaiseAndSetIfChanged(ref _advice, value);
    }
}
