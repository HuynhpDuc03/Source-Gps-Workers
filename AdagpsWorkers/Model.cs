using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace AdagpsWorkers
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Datum
    {
        public string vehicle_id { get; set; }
        public string vehicle_name { get; set; }
        public string plate { get; set; }
        public string expired { get; set; }
        public string imei { get; set; }
        public string user_name { get; set; }
        public string trk_time { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string altitude { get; set; }
        public string direction { get; set; }
        public string satellites { get; set; }
        public string mileage { get; set; }
        public string address { get; set; }
        public string dev_status { get; set; }
        public string speed { get; set; }
        public string v_limit_max { get; set; }
        public string distance_on_day { get; set; }
        public string battery_level { get; set; }
        public string engine { get; set; }
        public string door_is_open { get; set; }
        public string conditional { get; set; }
        public string driver_code { get; set; }
        public string driver_name { get; set; }
        public string driver_phone { get; set; }
        public string driver_expired { get; set; }
        public string one_day_running_time { get; set; }
        public string stop_count_on_day { get; set; }
        public string over_speed_count_on_day { get; set; }
        public string continue_driving_time { get; set; }
        public string mapid { get; set; }
        public string updated_date { get; set; }
        public string msg { get; set; }
    }

    public class Data
    {
        public int code { get; set; }
        public bool msg { get; set; }
        public List<Datum> data { get; set; }
    }
    public class GoTrackTracking
    {
        public string timestamp { get; set; }
        public string status { get; set; }
        public string datetime { get; set; }
        public string message { get; set; }
        public string messageCode { get; set; }
        public List<DataGoTracking> result { get; set; }

    }
    public class DataGoTracking
    {
        [JsonProperty("id")]
        public string vehicle_id { get; set; }
        [JsonProperty("name")]
        public string vehicle_name { get; set; }
        [JsonProperty("numberPlate")]
        public string plate { get; set; }
        [JsonProperty("expiredAt")]
        public string expired { get; set; }
        [JsonProperty("imei")]
        public string imei { get; set; }
        public string user_name { get; set; } = "GoTrack_nPL";
        //[JsonProperty("updatetimeGPS")]
        public string trk_time { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        [JsonProperty("lat")]
        public string latitude { get; set; }
        [JsonProperty("lng")]
        public string longitude { get; set; }
        public string altitude { get; set; } = string.Empty;
        [JsonProperty("direction")]
        public string direction { get; set; }
        public string satellites { get; set; } = string.Empty;
        [JsonProperty("odometer")]
        public string mileage { get; set; } 
        [JsonProperty("address")]
        public string address { get; set; }
        public string dev_status { get; set; } = string.Empty;
        [JsonProperty("speed")]
        public string speed { get; set; }
        public string v_limit_max { get; set; } = string.Empty;
        [JsonProperty("dayDistance")]
        public string distance_on_day { get; set; }
        [JsonProperty("powerVoltage")]
        public string battery_level { get; set; }
        public string engine { get; set; } = string.Empty;
        public string door_is_open { get; set; } = string.Empty;
        public string conditional { get; set; } = string.Empty;
        [JsonProperty("driver")]
        public string driver_code { get; set; } = string.Empty;
        public string driver_name { get; set; } = string.Empty;
        public string driver_phone { get; set; } = string.Empty;
        public string driver_expired { get; set; } = string.Empty;
        [JsonProperty("dayDrivingTime")]
        public string one_day_running_time { get; set; }
        public string stop_count_on_day { get; set; } = string.Empty;
        public string over_speed_count_on_day { get; set; } = string.Empty;
        [JsonProperty("drivingTime")]
        public string continue_driving_time { get; set; }
        public string mapid { get; set; } = "-1";
        public string updated_date { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        public string msg { get; set; } = string.Empty;
    }


    public class MaintenanceSupplyPrices
    {
        public string LemonID { get; set; }
        public string Period { get; set; }
    }

    public class PriceMaterial
    {
        public int Period { get; set; }
        public string MaterialID { get; set; }
        public string MaterialUnit { get; set; }
        public double MaterialUnitPrice { get; set; }
    }

    public class Company
    {
        public int ID { get; set; }
        public string LemonID { get; set; }
    }
}