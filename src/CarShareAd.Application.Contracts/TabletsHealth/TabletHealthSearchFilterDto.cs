using CarShareAd.Enums;
using System;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.TabletsHealth
{
    public class TabletHealthSearchFilterDto : PagedAndSortedResultRequestDto
    {
        public string? Filter { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int HealthType { get; set; }
        public Guid? TabletId { get; set; }
        public Guid? VehicleId { get; set; }

        public bool IsFilteringByStartDate
        {
            get
            {
                return StartDate.HasValue;
            }
        }

        public bool IsFilteringByEndDate
        {
            get
            {
                return EndDate.HasValue;
            }
        }

        public bool IsFilteringByDates
        {
            get
            {
                return IsFilteringByStartDate && IsFilteringByEndDate;
            }
        }


        public bool IsFilteringByHealthType
        {
            get
            {
                return HealthType > 0;
            }
        }

        public bool IsFilteringByTabletId
        {
            get
            {
                return TabletId.HasValue && TabletId != Guid.Empty;
            }
        }

        public bool IsFilteringByVehicleId
        {
            get
            {
                return VehicleId.HasValue && VehicleId != Guid.Empty;
            }
        }

        public bool IsAnyFilterApplied
        {
            get
            {
                return IsFilteringByStartDate || IsFilteringByEndDate || IsFilteringByHealthType || IsFilteringByTabletId ||
                    IsFilteringByVehicleId || !string.IsNullOrWhiteSpace(Filter);
            }
        }
    }
}
