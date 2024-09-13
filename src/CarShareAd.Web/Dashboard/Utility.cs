using Microsoft.Extensions.Localization;
using System;

namespace CarShareAd.Web.Dashboard
{
    public class Utility : IUtility
    {
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;

        public Utility(IStringLocalizer<Localization.CarShareAdResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public string FormatAdTime(int totalAdTimeInSeconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(totalAdTimeInSeconds);

            if (time.TotalSeconds < 60)
            {
                return $"{time.Seconds} {_stringLocalizer.GetString("AdTimeInSeconds")}";
            }
            else if (time.TotalMinutes < 60)
            {
                return $"{time.Minutes} {_stringLocalizer.GetString("AdTimeInMinutes")}";
            }
            else
            {
                return $"{(int)time.TotalHours} {_stringLocalizer.GetString("AdTimeInHours")}";
            }
        }
    }
}
