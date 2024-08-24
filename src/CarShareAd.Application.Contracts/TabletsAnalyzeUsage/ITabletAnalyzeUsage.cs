using System;
using Volo.Abp.Application.Services;

namespace CarShareAd.TabletsAnalyzeUsage
{
    public interface ITabletAnalyzeUsage : ICrudAppService<
        TabletAnalyzeUsageDto,
        Guid,
        TabletAnalyzeUsageSearchFilterDto,
        object>
    { }
}
