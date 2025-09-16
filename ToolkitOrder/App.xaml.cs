using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;
using ToolkitOrder.ViewModels;

namespace ToolkitOrder
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // using Microsoft.Extensions.DependencyInjection;
            var services = new ServiceCollection();

            // 서비스
            services.AddSingleton<IOrderService, InMemoryOrderService>();

            // VM (Transient 권장)
            services.AddTransient<ToolkitOrder.ViewModels.MainViewModel>();
            services.AddTransient<ToolkitOrder.ViewModels.OrderListViewModel>();
            services.AddTransient<ToolkitOrder.ViewModels.OrderDetailViewModel>();

            // View (Transient)
            services.AddTransient<ToolkitOrder.Views.MainWindow>();
            services.AddTransient<ToolkitOrder.Views.OrderListView>();
            services.AddTransient<ToolkitOrder.Views.OrderDetailView>();

            var provider = services.BuildServiceProvider();

            // MainWindow DataContext 주입
            var scope = provider.CreateScope();
            var mainWindow = scope.ServiceProvider.GetRequiredService<ToolkitOrder.Views.MainWindow>();
            mainWindow.DataContext = scope.ServiceProvider.GetRequiredService<ToolkitOrder.ViewModels.MainViewModel>();
            mainWindow.Closed += (_, __) => scope.Dispose();
            mainWindow.Show();
        }
    }

}
