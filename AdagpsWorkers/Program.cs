using AdaServices;
using APISmartCity.VietmapGeocodeServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Http;
using Serilog;
using Serilog.Events;
using System;

namespace AdagpsWorkers
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            //Console.OutputEncoding = System.Text.Encoding.UTF8;
            IConfiguration configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json", true, true).Build();
            Global.ConnectString = NamLongEncryption.DecryptData(configuration["ConnectionStrings:ApiKey"]);
            Global.IsLoggingEnabled = configuration.GetValue<bool>("IsLoggingEnabled");
            Global.ApiKey = configuration["Ada:ApiKey"];
            Global.AdaUpdateTime = configuration.GetValue<int>("AdaUpdateTime");
            Global.RouteUpdateTime = configuration.GetValue<int>("RouteUpdateTime");
            Global.NearRenewalDocsScheduleTime = configuration.GetValue<string>("NearRenewalDocsScheduleTime");
            Global.OverRenewalDocsScheduleTime = configuration.GetValue<string>("OverRenewalDocsScheduleTime");
            Global.OverETDETAUpdateTime = configuration.GetValue<int>("OverETDETAUpdateTime");
            Global.ReminderWorkUpdateTime = configuration.GetValue<int>("ReminderWorkUpdateTime");
            Global.ReminderCoordinatorUpdateTime = configuration.GetValue<int>("ReminderCoordinatorUpdateTime");
            Global.ReminderTheNormExceededScheduleTime = configuration.GetValue<string>("ReminderTheNormExceededScheduleTime");
            Global.ReminderToleranceExceededScheduleTime = configuration.GetValue<string>("ReminderToleranceExceededScheduleTime");
            Global.JobDriverRealMeal = configuration.GetValue<string>("JobDriverRealMeal");
            Global.MaintenanceSupplyPriceScheduleTime = configuration.GetValue<int>("MaintenanceSupplyPriceScheduleTime");

            Log.Logger = new LoggerConfiguration()
                .Filter.ByExcluding(_ => !Global.IsLoggingEnabled)
                .MinimumLevel.Debug()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .WriteTo.File(configuration["LogFile"], rollingInterval: RollingInterval.Hour)
                //.WriteTo.Console()
                .CreateLogger();

            try
            {
                Console.WriteLine("Starting up the service");
                Log.Information("Starting up the service");
                CreateHostBuilder(args).Build().Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "There was a problem starting the serivce");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        public static IHostBuilder CreateHostBuilder(string[] args)
        {
            return Host.CreateDefaultBuilder(args)
                .UseWindowsService()
                .ConfigureServices((_, services) =>
                {
                    services.AddHttpClient("Ada", config =>
                    {
                        config.BaseAddress = new Uri("http://apiv4.adagps.com/index.php/");
                    });
                    services.AddHttpClient("GoTrack", config =>
                    {
                        config.BaseAddress = new Uri("https://gps.gotrack.vn/api/v1/");
                    });
                    services.AddHttpClient("TrackingVN", config =>
                    {
                        config.BaseAddress = new Uri("https://api.tracking.vn/");
                    });
                    services.AddScoped<AdaService>();
                    services.AddScoped<GoTrackGPSServices>();
                    services.AddScoped<TrackingVNService>();
                    services.AddScoped<KimTinService>();
                    services.AddHostedService<NearRenewalDocsWorker>();
                    services.AddHostedService<OverRenewalDocsWorker>();
                    services.AddHostedService<OverETDETAWorker>();
                    //services.AddHostedService<ReminderWorkCoordinatorWorker>();
                    ////services.AddHostedService<ReminderWorkWorker>();
                    //services.AddHostedService<TheNormExceededWorker>();
                    //services.AddHostedService<ToleranceExceededWorker>();
                    services.AddHostedService<UpdateRouteDistanceWorker>();
                    //services.AddHostedService<DriverRealMealsWorker>();
                    services.AddHostedService<TruncateZkey>();
                    services.AddHostedService<MaintenanceSupplyPriceWorker>();
                    services.AddHostedService<Worker>();
                    services.AddHostedService<Worker120Minutes>();
                    services.AddHostedService<Worker30Minutes>();
                    services.AddHostedService<Worker60Minutes>();
                    services.AddHostedService<Worker5Minutes>();
                    services.RemoveAll<IHttpMessageHandlerBuilderFilter>();
                })
                .UseSerilog();
        }
    }
}