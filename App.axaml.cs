using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using DivinationSharp.ViewModels;
using DivinationSharp.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics;

namespace DivinationSharp;

/// <summary>
/// Avalonia 应用类
/// </summary>
public partial class App : Application
{
    private readonly IServiceProvider _serviceProvider;

    public App(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public override void Initialize()
    {
        try
        {
            AvaloniaXamlLoader.Load(this);
            Debug.WriteLine("App.Initialize() completed");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"App.Initialize() error: {ex}");
            throw;
        }
    }

    public override void OnFrameworkInitializationCompleted()
    {
        try
        {
            Debug.WriteLine("OnFrameworkInitializationCompleted() started");

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                Debug.WriteLine("Creating MainWindow...");
                var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
                Debug.WriteLine("MainWindow created");

                Debug.WriteLine("Creating MainWindowViewModel...");
                var mainWindowViewModel = _serviceProvider.GetRequiredService<MainWindowViewModel>();
                Debug.WriteLine("MainWindowViewModel created");

                mainWindow.DataContext = mainWindowViewModel;
                desktop.MainWindow = mainWindow;
                Debug.WriteLine("MainWindow assigned to desktop");
            }
            else
            {
                Debug.WriteLine($"ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime: {ApplicationLifetime?.GetType().Name}");
            }

            base.OnFrameworkInitializationCompleted();
            Debug.WriteLine("OnFrameworkInitializationCompleted() finished");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"OnFrameworkInitializationCompleted() error: {ex}");
            Console.WriteLine($"Error: {ex}");
            throw;
        }
    }
}
