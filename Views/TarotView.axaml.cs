using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace DivinationSharp.Views;

public partial class TarotView : UserControl
{
    public TarotView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
