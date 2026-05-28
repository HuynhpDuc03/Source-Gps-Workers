using AdagpsWorkers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace AdaServices
{
    public class AdaService
    {
        private IHttpClientFactory _httpClientFactory { get; }

        public AdaService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<List<Datum>> TrackingData()
        {
            var httpClient = _httpClientFactory.CreateClient("Ada");
            var requestMessage = new HttpRequestMessage(HttpMethod.Get, "GetTrackingData?username=ctykimtin");
            requestMessage.Headers.TryAddWithoutValidation("X-API-KEY", Global.ApiKey);
            requestMessage.Headers.TryAddWithoutValidation("Content-Type", "application/json");
            var response = await httpClient.SendAsync(requestMessage);
            var result = JsonConvert.DeserializeObject<Data>(await response.Content.ReadAsStringAsync());
            string FromDate = DateTime.Now.AddMinutes(-2).ToString("yyyy-MM-dd HH:mm:ss");
            string ToDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            foreach (var datum in result.data)
            {
                var request = new HttpRequestMessage(HttpMethod.Get, $"GetHistoryDataByTrktime?username=ctykimtin&vehicleid={datum.vehicle_id}&fromdate={FromDate}&todate={ToDate}");
                request.Headers.TryAddWithoutValidation("X-API-KEY", Global.ApiKey);
                request.Headers.TryAddWithoutValidation("Content-Type", "application/json");
                response = await httpClient.SendAsync(request);
                var results = JsonConvert.DeserializeObject<Data>(await response.Content.ReadAsStringAsync());
                if (results.data?.Count > 0)
                {
                    datum.direction = results.data?[0]?.direction;
                    datum.mileage = results.data?[0]?.mileage;
                }
            }
            return result.data;
        }
    }
}