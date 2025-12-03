using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestsTools.Models;
using WeatherApiClient.Models.OpenWeatherMap;

namespace TestsTools.Services
{
    public class McpService
    {
        private readonly HttpClient _httpClient3_0;
        private readonly IConfiguration _config;
        public McpService(HttpClient http, IConfiguration config)
        {
            _httpClient3_0 = http;
            _config = config;
            _httpClient3_0.BaseAddress = new Uri("https://api.openweathermap.org/data/3.0/");
        }

        public async Task<McpResponse> CallMcpAsync(string tool, Dictionary<string, object> parameters)
        {
            var result = await DailyAggregationAPIAsync(
                Convert.ToDouble(parameters["lat"]),
                Convert.ToDouble(parameters["lon"]),
                "2025-11-04"
            );
            var response = new McpResponse();
            response.Data = result;

            return response;
        }

        public async Task<string> DailyAggregationAPIAsync(double lat, double lon, string date)
        {
            var urlCall = "onecall/day_summary?lat={0}&lon={1}&date={2}&appid={3}&units=metric";

            var token = _config["WeatherApi"];

            string url = String.Format(urlCall, lat.ToString().Replace(",", "."), lon.ToString().Replace(",", "."), date, token);
            var response = await _httpClient3_0.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return content;
            }
            return null;
        }
    }
}
