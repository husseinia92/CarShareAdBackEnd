namespace CarShareAd.Dashboard
{
    public class DashboardStatisticsDto
    {
        public int TotalNumberOfVehicles { get; set; }
        public int TotalAdDisplay { get; set; }
        public int TotalAdTimeInSeconds { get; set; }
        public int LeadScanCountOverall { get; set; }
        public int VoucherScanCountOverall { get; set; }
        public int LeadScanCountFiltered { get; set; }
        public int VoucherScanCountFiltered { get; set; }
        public int TotalVoucherDownloads { get; set; }
        public int ExternalUrlScanCountFiltered { get; set; }
        public int ExternalUrlScanCountOverall { get; set; }
        public int VoucherDownloadsCountFiltered { get; set; }
        public string FormattedTotalAdTime { get; set; }
        public bool IsLeadFeatureDisabled { get; set; }
        public bool IsVoucherFeatureDisabled { get; set; }
        public bool IsExternalResourceURLFeatureDisabled { get; set; }
        public int LeadCountFiltered { get; set; } // Added leads
        public bool IsAdvertisementExpired { get; set; }
        public string AdvertisementName { get; set; }
    }
}