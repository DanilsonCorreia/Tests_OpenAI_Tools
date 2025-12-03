using System.Text.Json.Serialization;

namespace WeatherApiClient.Models.OpenWeatherMap
{
    public class DailyAggregationResponse
    {
        [JsonPropertyName("lat")]
        public double Latitude { get; set; }

        [JsonPropertyName("lon")]
        public double Longitude { get; set; }

        [JsonPropertyName("tz")]
        public string Timezone { get; set; }

        [JsonPropertyName("date")]
        public string Date { get; set; }

        [JsonPropertyName("units")]
        public string Units { get; set; }

        [JsonPropertyName("cloud_cover")]
        public CloudCover CloudCover { get; set; }

        [JsonPropertyName("humidity")]
        public Humidity Humidity { get; set; }

        [JsonPropertyName("precipitation")]
        public Precipitation Precipitation { get; set; }

        [JsonPropertyName("pressure")]
        public Pressure Pressure { get; set; }

        [JsonPropertyName("temperature")]
        public Temperature Temperature { get; set; }

        [JsonPropertyName("wind")]
        public Windd Wind { get; set; }
    }

    public class CloudCover
    {
        [JsonPropertyName("afternoon")]
        public double Afternoon { get; set; }
    }

    public class Humidity
    {
        [JsonPropertyName("afternoon")]
        public double Afternoon { get; set; }
    }

    public class Precipitation
    {
        [JsonPropertyName("total")]
        public double Total { get; set; }
    }

    public class Pressure
    {
        [JsonPropertyName("afternoon")]
        public double Afternoon { get; set; }
    }

    public class Temperature
    {
        [JsonPropertyName("min")]
        public double Min { get; set; }

        [JsonPropertyName("max")]
        public double Max { get; set; }

        [JsonPropertyName("afternoon")]
        public double Afternoon { get; set; }

        [JsonPropertyName("night")]
        public double Night { get; set; }

        [JsonPropertyName("evening")]
        public double Evening { get; set; }

        [JsonPropertyName("morning")]
        public double Morning { get; set; }
    }

    public class Windd
    {
        [JsonPropertyName("max")]
        public WindMax Max { get; set; }
    }

    public class WindMax
    {
        [JsonPropertyName("speed")]
        public double Speed { get; set; }

        [JsonPropertyName("direction")]
        public double Direction { get; set; }
    }
}
