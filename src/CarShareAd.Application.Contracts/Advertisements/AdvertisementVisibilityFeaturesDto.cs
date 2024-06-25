using System;
using System.Collections.Generic;
using System.Text;

namespace CarShareAd.Advertisements
{
    public class AdvertisementVisibilityFeaturesDto
    {
        public bool IsLeadFormEnabled { get; set; }
        public bool IsVoucherEnabled { get; set; }
        public string AdvertisementFileName { get; set; }
        public string VoucherFileName { get; set; }
        public bool IsExternalResourceEnabled { get; set; }
        public string ExternalResourceURL { get; set; }
    }
}
