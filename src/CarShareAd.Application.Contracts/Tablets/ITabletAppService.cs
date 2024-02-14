using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;

namespace CarShareAd.Tablets
{
    public interface ITabletAppService : ICrudAppService<
        TabletDto,
        Guid,
        TabletSearchFilterDto,
        UpdateTabletDto>
    { }
}
