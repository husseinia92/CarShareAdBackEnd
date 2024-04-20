using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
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
        Task<string> GetAdvertiserNameByIdByAdvertisementId(Guid id);
    }
}
