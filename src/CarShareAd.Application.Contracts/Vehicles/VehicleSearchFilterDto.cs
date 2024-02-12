using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.Vehicles
{
    public class VehicleSearchFilterDto : PagedAndSortedResultRequestDto
    {
        public string? Filter { get; set; }
    }
}
