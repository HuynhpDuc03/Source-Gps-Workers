using AdagpsWorkers;
using Dapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace AdaServices
{
    public class TrackingVNService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public TrackingVNService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<List<Datum>> TrackingDataTrackingVN()
        {
            var token = await GetValidToken();
            var httpClient = _httpClientFactory.CreateClient("TrackingVN");

            var request = new HttpRequestMessage(HttpMethod.Post, "users/getstatus/1");
            request.Headers.TryAddWithoutValidation("token", token);
            request.Headers.TryAddWithoutValidation("Content-Type", "application/json");

            var response = await httpClient.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            var resultObj = JsonConvert.DeserializeObject<TrackingVNResponse>(json);

            if (resultObj?.Code != 0 || resultObj.Result == null)
                return new List<Datum>();

            var vehicles = new List<Datum>();

            foreach (var item in resultObj.Result)
            {
                var datum = new Datum
                {
                    vehicle_id = item.BS ?? "",
                    vehicle_name = item.N ?? "",
                    plate = item.BS ?? "",
                    expired = "",
                    imei = "",
                    user_name = "TrackingVN_nPL",
                    trk_time = ConvertUnix(item.T),
                    latitude = item.La?.ToString() ?? "",
                    longitude = item.Lo?.ToString() ?? "",
                    altitude = "",
                    direction = item.R ?? "",
                    satellites = "",
                    mileage = "",
                    address = "",
                    dev_status = item.ST ?? "",

                    // Parse Speed
                    speed = ParseSpeed(item.V),

                    v_limit_max = "",
                    distance_on_day = "0",
                    battery_level = item.F ?? "",
                    engine = (item.S > 0 ? "1" : "0"),
                    door_is_open = "",
                    conditional = item.C ?? "",
                    driver_code = "",
                    driver_name = "",
                    driver_phone = "",
                    driver_expired = "",

                    // Nếu không có dữ liệu → null
                    one_day_running_time = null,
                    stop_count_on_day = null,
                    over_speed_count_on_day = null,
                    continue_driving_time = string.IsNullOrEmpty(item.D) ? null : item.D,

                    mapid = "TRACKINGVN",
                    updated_date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    msg = ""
                };

                // ===== LẤY MILEAGE =====
                var history = await GetVehicleDetail(item.BS, token);

                if (history != null)
                {
                    datum.mileage = history.mileage ?? "";
                    datum.distance_on_day = history.distance_on_day;
                }

                vehicles.Add(datum);
            }

            return vehicles;
        }

        private async Task<TrackingVNMileageResult?> GetVehicleDetail(string plate, string token)
        {
            var httpClient = _httpClientFactory.CreateClient("TrackingVN");

            var request = new HttpRequestMessage(HttpMethod.Post,
                $"users/getvehicledetail/?trackName={plate}");

            request.Headers.TryAddWithoutValidation("token", token);
            request.Headers.TryAddWithoutValidation("Content-Type", "application/json");

            var response = await httpClient.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            var resultObj = JsonConvert.DeserializeObject<TrackingVNHistoryResponse>(json);

            if (resultObj?.Code != 0 || resultObj.Result == null)
                return null;

            var r = resultObj.Result;

            return new TrackingVNMileageResult
            {
                mileage = r?.O ?? "",
                distance_on_day = r?.K.ToString() ?? "0"
            };
        }


        private async Task<string> GetValidToken()
        {
            using var connection = new SqlConnection(Global.ConnectString);

            var tokenInfo = await connection.QueryFirstOrDefaultAsync<TokenInfo>(
                @"SELECT TOP 1 UserToken, TimeExpire 
          FROM NLLogistic.dbo.TrackingVNTokens 
          ORDER BY CreatedDate DESC");

            if (tokenInfo == null || tokenInfo.TimeExpire <= DateTime.Now)
            {
                await connection.ExecuteAsync(
                    "NLLogistic.dbo.GetAPI_TrackingVN_RefreshToken",
                    commandType: CommandType.StoredProcedure);

                tokenInfo = await connection.QueryFirstOrDefaultAsync<TokenInfo>(
                    @"SELECT TOP 1 UserToken, TimeExpire 
              FROM NLLogistic.dbo.TrackingVNTokens 
              ORDER BY CreatedDate DESC");

                if (tokenInfo == null)
                    throw new Exception("Token refresh failed");
            }

            return tokenInfo.UserToken;
        }

        private string ConvertUnix(string raw)
        {
            try
            {
                if (string.IsNullOrEmpty(raw))
                    return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                var ms = long.Parse(raw.Substring(6, raw.IndexOf('+') - 6));
                var date = DateTimeOffset.FromUnixTimeMilliseconds(ms).LocalDateTime;

                return date.ToString("yyyy-MM-dd HH:mm:ss");
            }
            catch
            {
                return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            }
        }

        // Parse Speed
        private string ParseSpeed(string raw)
        {
            if (string.IsNullOrEmpty(raw))
                return "0";

            raw = raw.ToLower();

            if (raw.Contains("dừng") || raw.Contains("đỗ"))
                return "0";

            var number = new string(raw.Where(char.IsDigit).ToArray());

            return string.IsNullOrEmpty(number) ? "0" : number;
        }
    }

    // ===== RESPONSE MODELS =====

    public class TrackingVNResponse
    {
        public int Code { get; set; }
        public List<TrackingVNVehicle> Result { get; set; }
    }

    public class TrackingVNVehicle
    {
        public string T { get; set; }
        public string V { get; set; }
        public decimal? La { get; set; }
        public decimal? Lo { get; set; }
        public string N { get; set; }
        public string BS { get; set; }
        public string R { get; set; }
        public string F { get; set; }
        public string C { get; set; }
        public string ST { get; set; }
        public string D { get; set; }
        public long S { get; set; }
    }

    public class TrackingVNHistoryResponse
    {
        public int Code { get; set; }
        public TrackingVNHistory Result { get; set; }
    }

    public class TrackingVNHistory
    {
        public string O { get; set; }
        public decimal K { get; set; }
    }

    public class TrackingVNMileageResult
    {
        public string mileage { get; set; }
        public string distance_on_day { get; set; }
    }

    public class TokenInfo
    {
        public string UserToken { get; set; }
        public DateTime TimeExpire { get; set; }
    }
}