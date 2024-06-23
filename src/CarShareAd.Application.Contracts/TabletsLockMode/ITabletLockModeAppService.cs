using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.TabletsLockMode
{
    public interface ITabletLockModeAppService
    {
        public Task<PagedResultDto<TabletsUnlockModeBlockedDto>> GetBlockedUnlockModeTabletsListAsync(TabletsUnlockModeBlockSearchFilterDto input);
        public Task<bool> UnblockUnlockModeTabletAsync(UnblockUnlockModeTabletDto input);
    }
}
