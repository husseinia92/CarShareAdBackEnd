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
        public Guid TabletId { get; set; }
        public int AdvertisementStatus { get; set; }
        public int AdvertisementNatureType { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Guid Id { get; set; }

        public bool IsAnyFilterApplied
        {
            get
            {
                return IsFilteringByAdvertiser || !string.IsNullOrWhiteSpace(Filter)
                    || IsFilteringByTablet || IsFilteringByAdvertisementStatus
                    || IsFilteringByAdvertisementNatureType
                    || IsFilteringByStartDate
                    || IsFilteringByEndDate
                    || IsFilteringByAdvertisementId;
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

        public bool IsFilteringByAdvertisementNatureType
        {
            get
            {
                return AdvertisementNatureType > 0;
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

        public bool IsFilteringByAdvertisementId
        {
            get
            {
                return Id != Guid.Empty;
            }
        }
    }
}
