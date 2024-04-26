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
        public Guid Id { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsFilteringByAdvertiser
        {
            get
            {
                return AdvertiserId != Guid.Empty;
            }
        }
        public bool IsFilteringByAdvertisement
        {
            get
            {
                return AdvertisementId != Guid.Empty;
            }
        }
        public bool IsFilteringByLeadId
        {
            get
            {
                return Id != Guid.Empty;
            }
        }
        public bool IsAnyFilterApplied
        {
            get
            {
                return IsFilteringByAdvertisement 
                    || IsFilteringByAdvertiser 
                    || IsFilteringByStartDate 
                    || IsFilteringByEndDate 
                    || !string.IsNullOrWhiteSpace(Filter)
                    || IsFilteringByLeadId; 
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
