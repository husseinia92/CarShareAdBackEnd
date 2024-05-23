using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace CarShareAd.TabletsHealth
{
    public interface ITabletHealthAppService : ICrudAppService<
        TabletHealthDto,
        Guid,
        TabletHealthSearchFilterDto,
        object>
    { }
}
