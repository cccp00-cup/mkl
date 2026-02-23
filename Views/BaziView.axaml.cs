using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace DivinationSharp.Views;

public partial class BaziView : UserControl
{
    public BaziView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
