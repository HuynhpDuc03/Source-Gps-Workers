using AdaServices;
using APISmartCity.VietmapGeocodeServices;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AdagpsWorkers
{
    public class UpdateRouteDistanceWorker : BackgroundService
    {
        private readonly ILogger<UpdateRouteDistanceWorker> _logger;
        private readonly IServiceProvider _serviceProvider;

        public UpdateRouteDistanceWorker(ILogger<UpdateRouteDistanceWorker> logger, IServiceProvider serviceProvider)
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

        public static string TransformPlateNumber(string plateNumber)
        {
            if (string.IsNullOrEmpty(plateNumber) || plateNumber.Length < 5)
                return plateNumber;
            
            string letters = plateNumber.Substring(0, 3); // assuming the letters are the first 3 characters
            string numbers = plateNumber.Substring(3); // the remaining characters are the numbers
    
            return $"{numbers}-{letters}";
        }


        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using IServiceScope scope = _serviceProvider.CreateScope();
                    AdaService firebaseServiceADA = scope.ServiceProvider.GetRequiredService<AdaService>();
                    GoTrackGPSServices firebaseServiceGoTrack = scope.ServiceProvider.GetRequiredService<GoTrackGPSServices>();                  
                    var responseADA = (await firebaseServiceADA.TrackingData()).Select(x => new Datum
                    {
                        vehicle_id = x.vehicle_id,
                        vehicle_name = x.vehicle_name,                       
                        plate = x.plate,
                        expired = x.expired,
                        imei = x.imei,
                        user_name = x.user_name,
                        trk_time = x.trk_time,
                        latitude = x.latitude,
                        longitude = x.longitude,
                        altitude = x.altitude,
                        direction = x.direction,
                        satellites = x.satellites,
                        mileage = x.mileage,
                        address = x.address,
                        dev_status = x.dev_status,
                        speed = x.speed,
                        v_limit_max = x.v_limit_max,
                        distance_on_day = x.distance_on_day,
                        battery_level = x.battery_level,
                        engine = x.engine,
                        door_is_open = x.door_is_open,
                        conditional = x.conditional,
                        driver_code = x.driver_code,
                        driver_name = x.driver_name,
                        driver_phone = x.driver_phone,
                        driver_expired = x.driver_expired,
                        one_day_running_time = x.one_day_running_time,
                        stop_count_on_day = x.stop_count_on_day,
                        over_speed_count_on_day = x.over_speed_count_on_day,
                        continue_driving_time = x.continue_driving_time,
                        mapid = x.mapid,
                        updated_date = x.updated_date,
                        msg = x.msg
                    }).ToList();
                    var dataFromGoTrack = (await firebaseServiceGoTrack.TrackingDataGoTrack()).Select(x => new Datum
                    {
                        vehicle_id = x.vehicle_id,
                        vehicle_name = TransformPlateNumber((string)x.vehicle_name),
                        plate = x.plate,
                        expired = x.expired,
                        imei = x.imei,
                        user_name = x.user_name,
                        trk_time = x.trk_time,
                        latitude = x.latitude,
                        longitude = x.longitude,
                        altitude = x.altitude,
                        direction = x.direction,
                        satellites = x.satellites,
                        mileage = x.mileage,
                        address = x.address,
                        dev_status = x.dev_status,
                        speed = x.speed,
                        v_limit_max = x.v_limit_max,
                        distance_on_day = x.distance_on_day,
                        battery_level = x.battery_level,
                        engine = x.engine,
                        door_is_open = x.door_is_open,
                        conditional = x.conditional,
                        driver_code = x.driver_code,
                        driver_name = x.driver_name,
                        driver_phone = x.driver_phone,
                        driver_expired = x.driver_expired,
                        one_day_running_time = x.one_day_running_time,
                        stop_count_on_day = x.stop_count_on_day,
                        over_speed_count_on_day = x.over_speed_count_on_day,
                        continue_driving_time = x.continue_driving_time,
                        mapid = x.mapid,
                        updated_date = x.updated_date,
                        msg = x.msg
                    }).ToList();

                    TrackingVNService trackingVNService = scope.ServiceProvider.GetRequiredService<TrackingVNService>();

                    var dataFromTrackingVN = await trackingVNService.TrackingDataTrackingVN();

                    var response = responseADA
                        .Concat(dataFromGoTrack)
                        .Concat(dataFromTrackingVN)  
                        .ToList();
                    //var response = responseADA.Concat(dataFromGoTrack).ToList();
                    Console.WriteLine(JsonConvert.SerializeObject(response, Formatting.Indented));

                    using (IDbConnection ServerManager = new SqlConnection(Global.ConnectString))
                    {
                        DataTable Table = response.ToDataTable();
                        Table.SetTypeName("Datum");
                        var parameters = new { @Type = "Add", @Table = Table };
                        ServerManager.Execute("GPSADAWorker", param: parameters, commandType: CommandType.StoredProcedure);

                        Log.Information($"{DateTime.Now} : {response.Count} | {response.Count(x => x.mileage is not null)}");
                    }
                    await Task.Delay(Global.AdaUpdateTime, stoppingToken);
                }
                catch (Exception ex)
                {
                    if (!ex.Message.Contains("is an invalid"))
                    {
                        Log.Error(ex.Message);
                    }
                    await Task.Delay(Global.AdaUpdateTime, stoppingToken);
                }
            }
        }

    }
}