using System;
using Volo.Abp.Application.Services;

namespace CarShareAd.TabletsAnalyzeUsage
{
    public interface ITabletAnalyzeUsageAppService : ICrudAppService<
        TabletAnalyzeUsageDto,
        Guid,
        TabletAnalyzeUsageSearchFilterDto,
        object>
    { }
}
