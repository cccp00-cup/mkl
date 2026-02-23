using Avalonia;
using Avalonia.ReactiveUI;
using DivinationSharp.Services;
using DivinationSharp.ViewModels;
using DivinationSharp.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.IO;

namespace DivinationSharp;

/// <summary>
/// DivinationSharp 程序入口
/// </summary>
public class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Starting DivinationSharp...");
            Console.WriteLine($"Current directory: {Directory.GetCurrentDirectory()}");
            Console.WriteLine($"Base directory: {AppContext.BaseDirectory}");

            BuildAvaloniaApp()
                .StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal error: {ex}");
            File.WriteAllText("error.log", ex.ToString());
            throw;
        }
    }

    /// <summary>
    /// 构建 Avalonia 应用
    /// </summary>
    public static AppBuilder BuildAvaloniaApp()
    {
        Console.WriteLine("Building Avalonia app...");

        // 构建配置
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .Build();

        Console.WriteLine("Configuration built");

        // 配置服务
        var services = new ServiceCollection();

        // 添加日志
        services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });

        // 添加配置
        services.AddSingleton<IConfiguration>(configuration);

        // 注册占卜服务
        services.AddSingleton<IBaziService, BaziService>();
        services.AddSingleton<ITarotService, TarotService>();
        services.AddSingleton<IZodiacService, ZodiacService>();
        services.AddSingleton<IIChingService, IChingService>();
        services.AddSingleton<IComputationalDivinationService, ComputationalDivinationService>();

        // 注册 ViewModels
        services.AddTransient<DailyFortuneViewModel>();
        services.AddTransient<BaziViewModel>();
        services.AddTransient<TarotViewModel>();
        services.AddTransient<ZodiacViewModel>();
        services.AddTransient<IChingViewModel>();
        services.AddTransient<ComputationalDivinationViewModel>();
        services.AddTransient<MainWindowViewModel>();

        // 注册 Views
        services.AddTransient<MainWindow>();
        services.AddTransient<DailyFortuneView>();
        services.AddTransient<BaziView>();
        services.AddTransient<TarotView>();
        services.AddTransient<ZodiacView>();
        services.AddTransient<IChingView>();
        services.AddTransient<ComputationalDivinationView>();

        Console.WriteLine("Services registered");

        // 构建服务提供者
        var serviceProvider = services.BuildServiceProvider();

        Console.WriteLine("Service provider built");

        // 存储服务提供者供应用使用
        ServiceProviderHolder.Instance = serviceProvider;

        Console.WriteLine("Creating AppBuilder...");

        return AppBuilder.Configure<App>(() => new App(serviceProvider))
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace()
            .UseReactiveUI();
    }
}

/// <summary>
/// 服务提供者持有者
/// </summary>
public static class ServiceProviderHolder
{
    public static IServiceProvider? Instance { get; set; }
}
