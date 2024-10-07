using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Drawing;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Volo.Abp;
using static CarShareAd.Weather.WeatherDto;
using Font = System.Drawing.Font;
using System.Net;

namespace CarShareAd.Weather
{
    [Authorize]
    [RemoteService(IsEnabled = false)]
    public class WeatherAppService : CarShareAdAppService, IWeatherAppService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public WeatherAppService(IConfiguration configuration, HttpClient httpClient)
        {
            _configuration = configuration;
            _httpClient = httpClient;
        }

        public async Task<ResultDto> Current(string location)
        {
            WeatherResponse weatherData = new();
            ResultDto resultDto = new();

            string url = $"http://api.weatherapi.com/v1/current.json?q={location}&lang=en&key={_configuration["WeatherAPI:Key"]}";
            var response = await _httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode) 
            {
                var content = await response.Content.ReadAsStringAsync();
                if (!string.IsNullOrWhiteSpace(content))
                {
                    weatherData = JsonConvert.DeserializeObject<WeatherResponse>(content)!;

                    if (weatherData.current != null)
                    {
                        resultDto.base64Image = CreateWeatherImage(weatherData);
                        resultDto.displayTime = Convert.ToInt32(_configuration["WeatherAPI:DisplayTime"]);
                    }
                }
            }  
            
            return resultDto;
        }

        private string CreateWeatherImage(WeatherResponse weatherData)
        {
            int width = 750;
            int height = 230;

            using (var bitmap = new Bitmap(width, height))
            {
                bitmap.SetResolution(100f, 100f);

                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.Purple);

                    DateTime dateTime = DateTime.Parse(weatherData.location.localtime);
                    graphics.DrawString($"Local Date & Time: {dateTime:dddd, MMMM d, yyyy hh:mm tt}", new Font("Arial", 20), Brushes.White, new PointF(20, 20));

                    graphics.DrawString($"Country: {weatherData.location.country}", new Font("Arial", 16), Brushes.White, new PointF(20, 60));

                    graphics.DrawString($"City: {weatherData.location.name}", new Font("Arial", 16), Brushes.White, new PointF(20, 100));

                    string weatherCondition = weatherData.current.condition.text;
                    graphics.DrawString($"Condition: {char.ToUpper(weatherCondition[0]) + weatherCondition[1..]}", new Font("Arial", 16), Brushes.White, new PointF(20, 140));

                    string temperature = $"{weatherData.current.temp_c} °C";
                    graphics.DrawString($"Temperature: {temperature}", new Font("Arial", 16), Brushes.White, new PointF(20, 180));

                    string iconUrl = "https:" + weatherData.current.condition.icon;
                    using (WebClient webClient = new WebClient())
                    {
                        byte[] imageBytes = webClient.DownloadData(iconUrl);
                        using (var iconStream = new System.IO.MemoryStream(imageBytes))
                        {
                            using (var iconImage = Image.FromStream(iconStream))
                            {
                                graphics.DrawImage(iconImage, new Rectangle(350, 120, 64, 64));  
                            }
                        }
                    }
                }

                using (var memoryStream = new System.IO.MemoryStream())
                {
                    bitmap.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Png);
                    byte[] finalImageBytes = memoryStream.ToArray();
                    return Convert.ToBase64String(finalImageBytes);
                }
            }
        }
    }
}
