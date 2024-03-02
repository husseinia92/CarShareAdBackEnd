using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.Tablets
{
    public class TabletSearchFilterDto : PagedAndSortedResultRequestDto
    {
        public string? Filter { get; set; }
    }
}
