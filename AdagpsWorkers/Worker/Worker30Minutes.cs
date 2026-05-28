using Dapper;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace AdagpsWorkers
{
    public class Worker30Minutes : BackgroundService
    {
        private readonly ILogger<Worker30Minutes> _logger;
        private readonly IServiceProvider _serviceProvider;

        public Worker30Minutes(ILogger<Worker30Minutes> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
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
                    using (IDbConnection ServerManager = new SqlConnection(Global.ConnectString))
                    {
                        var parameters = new { @Language = "vn" };
                        ServerManager.Execute("Worker30Minutes", param: parameters,
                            commandType: CommandType.StoredProcedure);
                        Log.Information($"{DateTime.Now} : Worker30Minutes");
                    }
                    await Task.Delay(1800000, stoppingToken);
                }
                catch (Exception ex)
                {
                    if (!ex.Message.Contains("is an invalid"))
                    {
                        Log.Error(ex.Message);
                    }
                    await Task.Delay(1800000, stoppingToken);
                }
            }
        }
    }
}