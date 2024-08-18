using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.Tablets
{
    public class TabletSearchFilterDto : PagedAndSortedResultRequestDto
    {
        public string? Filter { get; set; }
        public Guid VehicleId { get; set; }
        public int TabletNatureType { get; set; }

        public bool IsFilteringByVehicleId
        {
            get
            {
                return VehicleId != Guid.Empty;
            }
        }
        public bool IsFilteringByTabletNatureType
        {
            get
            {
                return TabletNatureType > 0;
            }
        }

        public bool IsAnyFilterApplied
        {
            get
            {
                return !string.IsNullOrWhiteSpace(Filter) || IsFilteringByVehicleId 
                    || IsFilteringByTabletNatureType;
            }
        }
    }
}
