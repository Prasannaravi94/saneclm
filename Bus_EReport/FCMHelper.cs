using System;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;

namespace Bus_EReport
{
    public class FCMHelper
    {
        private readonly HttpClient _httpClient;
        public FCMHelper(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public void CallSendNotificationApi(FCMRequest request)
        {
            try
            {
                var apiUrl = "http://api.san.one/api/FCM/sendNotification";
                var jsonRequest = JsonConvert.SerializeObject(request);
                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                var response = _httpClient.PostAsync(apiUrl, content).Result;
                if (response.IsSuccessStatusCode)
                {
                    var responseBody = response.Content.ReadAsStringAsync().Result;
                    Console.WriteLine("Response from API: " + responseBody);
                }
                else
                {
                    Console.WriteLine("Error: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calling API: " + ex.Message);
            }
        }

        public class FCMRequest
        {
            public string DeviceType { get; set; }
            public string Message { get; set; }
            public string iOS_Message { get; set; }
            public string Title { get; set; }
            public string FCMToken { get; set; }
        }
    }
}
