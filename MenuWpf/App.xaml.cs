using Framework;
using MenuWpf.ViewModels;
using MenuWpf.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Windows;

namespace MenuWpf
{
    public partial class App : Application
    {
        private readonly IHost _host;

        public IServiceProvider Services => _host.Services;

        public App()
        {
            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    services.AddDbContext<MenuDbContext>(options =>
                        options.UseSqlServer(
                            "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Mirantemenudb;Integrated Security=True"));

                    services.AddScoped<MenuRepository>();

                    services.AddSingleton<HomeViewModel>();
                    services.AddSingleton<MenuViewModel>();

                    services.AddSingleton<HomeView>();
                    services.AddSingleton<MenuView>();
                })
                .Build();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            using (var scope = Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<MenuDbContext>();
                context.Database.EnsureDeleted();
                context.Database.EnsureCreated();
            }

            var home = Services.GetRequiredService<HomeView>();
            home.DataContext = Services.GetRequiredService<HomeViewModel>();
            home.Show();

            base.OnStartup(e);
        }
    }
}