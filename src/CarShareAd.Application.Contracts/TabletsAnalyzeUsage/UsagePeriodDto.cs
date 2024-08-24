using System;

namespace CarShareAd.TabletsAnalyzeUsage
{
    public class UsagePeriodDto
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsOn { get; set; }
        public double DurationHours => Math.Round((EndTime - StartTime).TotalHours, 2);
        public double DurationMinutes => Math.Round((EndTime - StartTime).TotalMinutes, 2);
    }
}
