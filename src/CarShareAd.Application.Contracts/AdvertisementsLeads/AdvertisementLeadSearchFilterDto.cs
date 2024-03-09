using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.AdvertisementsLeads
{
    public class AdvertisementLeadSearchFilterDto : PagedAndSortedResultRequestDto
    {
        public Guid AdvertisementId { get; set; }
        public Guid AdvertiserId { get; set; }
        public string? Filter { get; set; }
        public bool IsFilteringByAdvertiser
        {
            get
            {
                return AdvertiserId != null && AdvertiserId != Guid.Empty;
            }
        }
        public bool IsFilteringByAdvertisement
        {
            get
            {
                return AdvertisementId != null && AdvertisementId != Guid.Empty;
            }
        }
        public bool IsAnyFilterApplied
        {
            get
            {
                return IsFilteringByAdvertiser || IsFilteringByAdvertisement || !string.IsNullOrWhiteSpace(Filter); 
            }
        }
    }
}
