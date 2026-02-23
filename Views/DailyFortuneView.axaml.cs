using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace DivinationSharp.Views;

/// <summary>
/// 每日运势视图
/// </summary>
public partial class DailyFortuneView : UserControl
{
    public DailyFortuneView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
