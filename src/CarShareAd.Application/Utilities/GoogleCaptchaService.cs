using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace CarShareAd.Utilities
{
    public class GoogleCaptchaService : IGoogleCaptchaService
    {
        private readonly IOptionsMonitor<GoogleCaptchaConfig> _options;
        public GoogleCaptchaService(IOptionsMonitor<GoogleCaptchaConfig> options)
        {
            _options = options;
        }
        public async Task<bool> VerifyToken(string token)
        {
            try
            {
                var url = $"https://www.google.com/recaptcha/api/siteverify?secret={ _options.CurrentValue.SecretKey}&response={token}";
                using var client = new HttpClient();
                var response = await client.GetAsync(url);
                if (response != null && response.StatusCode != HttpStatusCode.OK)
                {
                    return false;
                }
                var responseString = await response.Content.ReadAsStringAsync();
                var googleResult = JsonConvert.DeserializeObject<GoogleCaptchaResponse>(responseString);
                return googleResult.success && googleResult.score >= 0.5;
            }
            catch (Exception ex)
            {
                return false;
                throw;
            }
        }
    }
}
