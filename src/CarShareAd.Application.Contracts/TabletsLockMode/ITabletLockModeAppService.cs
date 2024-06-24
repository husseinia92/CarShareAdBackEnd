using System;
using Volo.Abp.Application.Services;

namespace CarShareAd.TabletsLockMode
{
    public interface ITabletLockModeAppService : ICrudAppService<
        TabletsUnlockModeBlockedDto,
        Guid,
        TabletsUnlockModeBlockSearchFilterDto,
        object>
    { }
}
