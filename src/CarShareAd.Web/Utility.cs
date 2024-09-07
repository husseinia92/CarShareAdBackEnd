using Microsoft.Extensions.Localization;
using System;
using System.Globalization;

namespace CarShareAd.Web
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
                return $"{time.Minutes} {_stringLocalizer.GetString("AdTimeInMinutes")} - {time.Seconds} {_stringLocalizer.GetString("AdTimeInSeconds")}";
            }
            else if (time.TotalHours < 24)
            {
                return $"{(int)time.TotalHours} {_stringLocalizer.GetString("AdTimeInHours")} - {time.Minutes} {_stringLocalizer.GetString("AdTimeInMinutes")}";
            }
            else
            {
                return $"{(int)time.TotalDays} {_stringLocalizer.GetString("AdTimeInDays")} - {(int)time.TotalHours % 24} {_stringLocalizer.GetString("AdTimeInHours")}";
            }
        }
    }

    public interface IUtility
    {
        string FormatAdTime(int totalAdTimeInSeconds);
    }
}
