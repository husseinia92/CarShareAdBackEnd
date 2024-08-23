using System.Threading.Tasks;

namespace CarShareAd.TabletsHealth
{
    public interface ITabletHealthMobileAppService
    {
        Task CreateAsync(TabletsHealthCreateDto input);
    }
}
