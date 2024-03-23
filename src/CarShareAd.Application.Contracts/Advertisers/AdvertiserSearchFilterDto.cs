using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.Advertisers
{
    public class AdvertiserSearchFilterDto : PagedAndSortedResultRequestDto
    {
        public string? Filter { get; set; }
    }
}
