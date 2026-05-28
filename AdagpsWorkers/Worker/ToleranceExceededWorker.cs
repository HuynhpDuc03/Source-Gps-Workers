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
    public class ToleranceExceededWorker : BackgroundService
    {
        private readonly ILogger<ToleranceExceededWorker> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly CrontabSchedule _crontabSchedule;
        private string Schedule = $"0 0 {Global.ReminderToleranceExceededScheduleTime} * * *";

        public ToleranceExceededWorker(ILogger<ToleranceExceededWorker> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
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
                    using (IDbConnection ServerManager = new SqlConnection(Global.ConnectString.Replace("NLLogistic", "NLConfiguration")))
                    {
                        var parameters = new { @Language = "vn", @Type = "TOLERANCE-EXCEEDED" };
                        ServerManager.Execute("Worker_ReminderNotification", param: parameters, commandType: CommandType.StoredProcedure);
                        Log.Information($"{DateTime.Now} : ReminderToleranceExceededScheduleTime");
                    }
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