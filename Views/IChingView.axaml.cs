using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace DivinationSharp.Views;

public partial class IChingView : UserControl
{
    public IChingView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
