using System.Collections.Generic;
using System;

namespace CarShareAd.Tablets
{
    public class DailyUsageReport
    {
        public DateTime Date { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public double TotalWorkingHours => Math.Round((CheckOut - CheckIn).TotalHours, 2);
        public double TotalWorkingMinutes => Math.Round((CheckOut - CheckIn).TotalMinutes, 2);
        public double TotalOnHours { get; set; }
        public double TotalOffHours { get; set; }
        public double TotalOnMinutes { get; set; }
        public double TotalOffMinutes { get; set; }
        public List<UsagePeriod> Periods { get; set; } = [];
        public double TotalDistance { get; set; }
    }
}
