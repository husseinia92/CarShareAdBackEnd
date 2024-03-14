using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.AdvertisementsLeads
{
    public class AdvertisementLeadSearchFilterDto : PagedAndSortedResultRequestDto
    {
        public Guid AdvertiserId { get; set; }
        public Guid AdvertisementId { get; set; }
        public string? Filter { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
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
                return IsFilteringByAdvertisement || IsFilteringByAdvertiser || IsFilteringByStartDate || IsFilteringByEndDate || !string.IsNullOrWhiteSpace(Filter); 
            }
        }
        public bool IsFilteringByStartDate
        {
            get
            {
                return StartDate != null && StartDate != DateTime.MinValue && StartDate != DateTime.MaxValue;
            }
        }
        public bool IsFilteringByEndDate
        {
            get
            {
                return EndDate != null && EndDate != DateTime.MinValue && EndDate != DateTime.MaxValue;
            }
        }
    }
}
