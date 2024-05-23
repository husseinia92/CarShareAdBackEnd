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
        public HealthType? HealthType { get; set; }
        public string? HealthValue { get; set; }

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

        public bool IsFilteringByHealthType
        {
            get
            {
                return HealthType.HasValue;
            }
        }

        public bool IsAnyFilterApplied
        {
            get
            {
                return IsFilteringByStartDate || IsFilteringByEndDate || IsFilteringByHealthType ||
                    !string.IsNullOrWhiteSpace(Filter) || !string.IsNullOrWhiteSpace(HealthValue);
            }
        }
    }
}
