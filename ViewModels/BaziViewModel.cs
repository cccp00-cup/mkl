using DivinationSharp.Services;
using ReactiveUI;
using System.Reactive;
using System.Threading.Tasks;

namespace DivinationSharp.ViewModels;

public class BaziViewModel : ViewModelBase
{
    private readonly IBaziService _baziService;

    private int _year = 1990;
    private int _month = 1;
    private int _day = 1;
    private int _hour = 12;
    private int _minute = 0;
    private string _yearPillar = string.Empty;
    private string _fortuneReading = string.Empty;
    private bool _isLoading;
    private bool _hasResult;

    public int Year
    {
        get => _year;
        set => this.RaiseAndSetIfChanged(ref _year, value);
    }

    public int Month
    {
        get => _month;
        set => this.RaiseAndSetIfChanged(ref _month, value);
    }

    public int Day
    {
        get => _day;
        set => this.RaiseAndSetIfChanged(ref _day, value);
    }

    public int Hour
    {
        get => _hour;
        set => this.RaiseAndSetIfChanged(ref _hour, value);
    }

    public int Minute
    {
        get => _minute;
        set => this.RaiseAndSetIfChanged(ref _minute, value);
    }

    public string YearPillar
    {
        get => _yearPillar;
        set => this.RaiseAndSetIfChanged(ref _yearPillar, value);
    }

    public string FortuneReading
    {
        get => _fortuneReading;
        set => this.RaiseAndSetIfChanged(ref _fortuneReading, value);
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

    public ReactiveCommand<Unit, Unit> CalculateCommand { get; }

    public BaziViewModel(IBaziService baziService)
    {
        _baziService = baziService;
        CalculateCommand = ReactiveCommand.CreateFromTask(CalculateAsync);
    }

    private async Task CalculateAsync()
    {
        IsLoading = true;
        HasResult = false;

        try
        {
            await Task.Delay(80);

            var birthTime = new DateTime(Year, Month, Day, Hour, Minute, 0);
            var bazi = _baziService.CalculateBazi(birthTime);

            YearPillar = bazi.ToString();
            FortuneReading = _baziService.GetFortuneReading(bazi);

            HasResult = true;
        }
        finally
        {
            IsLoading = false;
        }
    }
}
