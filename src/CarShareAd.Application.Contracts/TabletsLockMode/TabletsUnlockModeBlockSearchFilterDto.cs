using System;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.TabletsLockMode
{
    public class TabletsUnlockModeBlockSearchFilterDto : PagedAndSortedResultRequestDto
    {
        public string? Filter { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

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

        public bool IsAnyFilterApplied
        {
            get
            {
                return IsFilteringByStartDate || IsFilteringByEndDate || !string.IsNullOrWhiteSpace(Filter);
            }
        }
    }
}
