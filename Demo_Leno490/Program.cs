/* CLASS: Program
 * CREATED: 2025-12-10
 * DESC: Main entry point for the Demo_Leno490 application
 * AUTHOR: Robin von Neustayn
 * - Usage without explicit permission from the Author(s) is prohibited. - Copyright (c) 2025
 */

using Demo_Leno490._02_application.Services;
using Demo_Leno490._02_application.Services.Interfaces;
using Leno490.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Demo_Leno490
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            var host = CreateHostBuilder().Build();
            ServiceProvider = host.Services;

            Application.Run(ServiceProvider.GetRequiredService<DasboardView>());
        }
        public static IServiceProvider ServiceProvider { get; private set; }
        static IHostBuilder CreateHostBuilder()
        {
            //To-Do: put this in a config
            var connectionString = "server=38.242.152.106;port=3306;database=demo;user=demo;password=jIWOm37IWoP3paz3si6ECaDe54Yo3u";//context.Configuration.GetConnectionString("DemoDb"); -> Config
            var serverVersion = ServerVersion.AutoDetect(connectionString);
            

            return Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) => {
                    services.AddTransient<IUserService, UserService>();
                    services.AddTransient<IMarketplaceService, MarketplaceService>();
                    services.AddTransient<IProductGroupService, ProductGroupService>();
                    services.AddTransient<IFeeService, FeeService>();
                    services.AddTransient<IFeeCalculatorService, FeeCalculatorService>();
                    services.AddTransient<DasboardView>();
                    services.AddDbContext<ApplicationDbContext>(options => options.UseMySql(connectionString, serverVersion), ServiceLifetime.Transient, ServiceLifetime.Transient);
                });
        }
    }
}