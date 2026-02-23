using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.ReactiveUI;
using DivinationSharp.ViewModels;

namespace DivinationSharp.Views;

/// <summary>
/// 主窗口
/// </summary>
public partial class MainWindow : ReactiveWindow<MainWindowViewModel>
{
    public MainWindow()
    {
        InitializeComponent();

        // 绑定窗口控制按钮事件
        SetupWindowButtons();
        
        // 设置拖动功能
        SetupDragging();
        
        // 设置调整大小功能
        SetupResizing();
    }

    private void SetupWindowButtons()
    {
        if (CloseButton != null)
            CloseButton.Click += OnCloseButtonClick;
        if (MinimizeButton != null)
            MinimizeButton.Click += OnMinimizeButtonClick;
        if (MaximizeButton != null)
            MaximizeButton.Click += OnMaximizeButtonClick;
    }

    private void SetupDragging()
    {
        // 标题栏拖动
        if (TitleBar != null)
        {
            TitleBar.PointerPressed += OnTitleBarPointerPressed;
        }

        // 内容区标题栏拖动
        if (ContentTitleBar != null)
        {
            ContentTitleBar.PointerPressed += OnTitleBarPointerPressed;
        }
    }

    private void SetupResizing()
    {
        // 左边
        SetupResizeHandle(ResizeLeft, WindowEdge.West);
        // 右边
        SetupResizeHandle(ResizeRight, WindowEdge.East);
        // 顶部
        SetupResizeHandle(ResizeTop, WindowEdge.North);
        // 底部
        SetupResizeHandle(ResizeBottom, WindowEdge.South);
        // 左上角
        SetupResizeHandle(ResizeTopLeft, WindowEdge.NorthWest);
        // 右上角
        SetupResizeHandle(ResizeTopRight, WindowEdge.NorthEast);
        // 左下角
        SetupResizeHandle(ResizeBottomLeft, WindowEdge.SouthWest);
        // 右下角
        SetupResizeHandle(ResizeBottomRight, WindowEdge.SouthEast);
    }

    private void SetupResizeHandle(Border? handle, WindowEdge edge)
    {
        if (handle == null) return;

        handle.PointerPressed += (s, e) =>
        {
            if (e.Pointer.Type == PointerType.Mouse)
            {
                e.Pointer.Capture(handle);
                BeginResizeDrag(edge, e);
            }
        };
    }

    private void OnCloseButtonClick(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private void OnMinimizeButtonClick(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void OnMaximizeButtonClick(object? sender, RoutedEventArgs e)
    {
        if (WindowState == WindowState.Maximized)
        {
            WindowState = WindowState.Normal;
        }
        else
        {
            WindowState = WindowState.Maximized;
        }
    }

    private void OnTitleBarPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.Pointer.Type == PointerType.Mouse)
        {
            var properties = e.GetCurrentPoint(this).Properties;
            if (properties.IsLeftButtonPressed)
            {
                // 如果窗口已最大化，先恢复正常状态
                if (WindowState == WindowState.Maximized)
                {
                    WindowState = WindowState.Normal;
                }
                
                // 开始拖动窗口
                BeginMoveDrag(e);
            }
        }
    }
}
