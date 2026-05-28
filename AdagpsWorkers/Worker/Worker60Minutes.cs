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
    public class Worker60Minutes : BackgroundService
    {
        private readonly ILogger<Worker60Minutes> _logger;
        private readonly IServiceProvider _serviceProvider;

        public Worker60Minutes(ILogger<Worker60Minutes> logger, IServiceProvider serviceProvider)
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
                        ServerManager.Execute("Worker60Minutes", param: parameters,
                            commandType: CommandType.StoredProcedure);
                        Log.Information($"{DateTime.Now} : Worker60Minutes");
                    }
                    await Task.Delay(3600000, stoppingToken);
                }
                catch (Exception ex)
                {
                    if (!ex.Message.Contains("is an invalid"))
                    {
                        Log.Error(ex.Message);
                    }
                    await Task.Delay(3600000, stoppingToken);
                }
            }
        }
    }
}