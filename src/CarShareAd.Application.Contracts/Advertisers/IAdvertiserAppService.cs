using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace CarShareAd.Advertisers
{
    public interface IAdvertiserAppService : ICrudAppService<
            AdvertiserDto, 
            Guid,
            AdvertiserSearchFilterDto, 
            CreateUpdateAdvertiserDto> 
    {
        Task<List<AdvertiserDto>> GetAllActiveAsync();
        AdvertiserDto? GetAdvertisorByUserId(Guid id);
        Task<string> GetAdvertiserNameByAdvertisementId(Guid id);
        Task<List<AdvertiserUserDto>> GetAdvertiserUsersByIdAsync(Guid id);
        Task<bool> LinkUserWithAdvertiser(Guid userId, Guid advertiserId);
        Task<List<AdvertiserUserDto>> GetUsersAsync();
    }
}
