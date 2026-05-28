using APISmartCity.VietmapGeocodeServices;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NCrontab;
using Serilog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace AdagpsWorkers
{
    public class MaintenanceSupplyPriceWorker : BackgroundService
    {
        private readonly ILogger<ReminderWorkWorker> _logger;
        private readonly CrontabSchedule _crontabSchedule;
        private string Schedule = $"0 01 {Global.MaintenanceSupplyPriceScheduleTime} * * *";
        private readonly IServiceProvider _serviceProvider;

        public MaintenanceSupplyPriceWorker(ILogger<ReminderWorkWorker> logger, IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _crontabSchedule = CrontabSchedule.Parse(Schedule, new CrontabSchedule.ParseOptions { IncludingSeconds = true });
        }

        public override Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("The service has been started...");
            return base.StartAsync(cancellationToken);
        }

        public override Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("The service has been stopped...");
            return base.StopAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using IServiceScope scope = _serviceProvider.CreateScope();
                    KimTinService _kimTinService = scope.ServiceProvider.GetRequiredService<KimTinService>();
                    var timeNow = DateTime.Now;
                    var nextTime = _crontabSchedule.GetNextOccurrence(timeNow).AddSeconds(1);
                    await Task.Delay(nextTime - timeNow, stoppingToken);

                    using IDbConnection ServerManager = new SqlConnection(Global.ConnectString.Replace("NLLogistic", "NLConfiguration"));
                    Dictionary<string, object> parameters = new()
                        {
                            { "@Language", "vn" },
                            { "@Type", "Get" }
                        };
                    IEnumerable<Company> companies = await ServerManager.QueryAsync<Company>("ExecCompanyConfigs", param: parameters, commandType: CommandType.StoredProcedure);
                    foreach (var company in companies)
                    {
                        List<PriceMaterial> priceMaterials = new();
                        MaintenanceSupplyPrices maintenanceSupplyPrices = new()
                        {
                            Period = DateTime.Now.AddMonths(-1).ToString("yyyyMM"),
                            LemonID = "%"
                        };
                        priceMaterials.AddRange(await _kimTinService.GetPriceMaterial(company.LemonID, maintenanceSupplyPrices));
                        DataTable dataTable = priceMaterials.ToDataTable();
                        dataTable.SetTypeName("MaintenanceSupplyPrice");
                        parameters = new()
                            {
                                { "@type", "MergeMaintenanceSupplyPrices" },
                                { "@MaintenanceSupplyPrice", dataTable },
                                { "@CmpnID", company.ID.ToString() }
                            };
                        using IDbConnection NLLogistics = new SqlConnection(Global.ConnectString);
                        await NLLogistics.ExecuteAsync("ExecProcessDriverRepairs", param: parameters, commandType: CommandType.StoredProcedure);
                    }
                    Log.Information($"{DateTime.Now} : MaintenanceSupplyPrice");
                }
                catch (Exception ex)
                {
                    if (!ex.Message.Contains("is an invalid"))
                    {
                        Log.Error(ex.Message);
                    }
                }
            }
        }
    }
}