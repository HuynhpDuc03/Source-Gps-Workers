using AdagpsWorkers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net.Http;
using System.Threading.Tasks;

namespace AdagpsWorkers
{
    public class GoTrackGPSServices
    {
        private IHttpClientFactory _httpClientFactory { get; }

        public GoTrackGPSServices(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<List<DataGoTracking>> TrackingDataGoTrack()
        {
            var httpClient = _httpClientFactory.CreateClient("GoTrack");
            var requestMessage = new HttpRequestMessage(HttpMethod.Get, "tracking-vehicles?apikey=3F1402E75F924BFD9EE79A460E807030");
            requestMessage.Headers.Add("Accept", "application/json");
            var response = await httpClient.SendAsync(requestMessage);
            var jsonData = await response.Content.ReadAsStringAsync();
            var resultGPS = JsonConvert.DeserializeObject<GoTrackTracking>(jsonData);        
            string FromDate = DateTime.Now.AddMinutes(-2).ToString("yyyy-MM-dd HH:mm:ss");
            string ToDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
           
            return resultGPS.result;        
        }

        internal Task<List<DataType>> GetDataAsync()
        {
            throw new NotImplementedException();
        }
    }
}