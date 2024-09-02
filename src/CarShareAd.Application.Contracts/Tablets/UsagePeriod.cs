using System;

namespace CarShareAd.Tablets
{
    public class UsagePeriod
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsOn { get; set; }
        public double DurationHours => (EndTime - StartTime).TotalHours;
        public double DurationMinutes => (EndTime - StartTime).TotalMinutes; 
    }
}
