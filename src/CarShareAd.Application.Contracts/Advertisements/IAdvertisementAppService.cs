using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace CarShareAd.Advertisements
{
    public interface IAdvertisementAppService : ICrudAppService<
        AdvertisementDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateAdvertisementDto, UpdateAdvertisementDto>
    {
        Task<DownloadAdvertisementDto> DownloadVoucher(Guid id);
        Task<Guid> GetAdvertiserIdByAdvertisementId(Guid id);
    }
}
