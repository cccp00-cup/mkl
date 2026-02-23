using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace DivinationSharp.Views;

public partial class ZodiacView : UserControl
{
    public ZodiacView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
