using System.Threading.Tasks;

namespace CarShareAd.TabletsLockMode
{
    public interface ITabletLockModeMobileAppService
    {
        Task<bool> NotifyLockModeAsync(TabletsLockModeNotifyDto input);
        Task<bool> ValidateUnlockModeAsync(TabletsLockModeValidateDto input);
    }
}
