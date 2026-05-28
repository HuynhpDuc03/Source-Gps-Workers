using Dapper;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NCrontab;
using Serilog;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace AdagpsWorkers
{
    public class DriverRealMealsWorker : BackgroundService
    {
        private readonly ILogger<DriverRealMealsWorker> _logger;
        private readonly CrontabSchedule _crontabSchedule;
        private string Schedule = $"0 29 {Global.JobDriverRealMeal} * * *";

        public DriverRealMealsWorker(ILogger<DriverRealMealsWorker> logger)
        {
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
                var timeNow = DateTime.Now;
                var nextTime = _crontabSchedule.GetNextOccurrence(timeNow).AddSeconds(1);
                await Task.Delay(nextTime - timeNow, stoppingToken);
                try
                {
                    using IDbConnection ServerManager = new SqlConnection(Global.ConnectString);
                    ServerManager.Execute("JobDriverRealMeals", commandType: CommandType.StoredProcedure);
                    Log.Information($"{DateTime.Now} : JobDriverRealMeals");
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