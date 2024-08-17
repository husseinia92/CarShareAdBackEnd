using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.Advertisements
{
    public class AdvertisementSearchFilterDto : PagedAndSortedResultRequestDto
    {
        public string? Filter { get; set; }
        public Guid AdvertiserId { get; set; }
        public bool ShowDemoAdvertisementsOnly { get; set; }
        public Guid TabletId { get; set; }
        public int AdvertisementStatus { get; set; }

        public bool IsAnyFilterApplied
        {
            get
            {
                return IsFilteringByAdvertiser || !string.IsNullOrWhiteSpace(Filter) 
                    || IsFilteringByTablet || IsFilteringByAdvertisementStatus || ShowDemoAdvertisementsOnly 
                    || !ShowDemoAdvertisementsOnly;
            }
        }

        public bool IsFilteringByAdvertiser
        {
            get
            {
                return AdvertiserId != Guid.Empty;
            }
        }

        public bool IsFilteringByTablet
        {
            get
            {
                return TabletId != Guid.Empty;
            }
        }

        public bool IsFilteringByAdvertisementStatus
        {
            get
            {
                return AdvertisementStatus > 0;
            }
        }
    }
}
