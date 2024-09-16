using System;

namespace CarShareAd.Dashboard
{
    public class DailyStatisticsDto
    {
        public string DayOfWeek { get; set; }
        public int TotalFacesDisplayed { get; set; }
    }

    public class DapperDailyStatistics
    {
        public DateTime TrackingDate { get; set; }
        public int TotalCount { get; set; }
    }
}
