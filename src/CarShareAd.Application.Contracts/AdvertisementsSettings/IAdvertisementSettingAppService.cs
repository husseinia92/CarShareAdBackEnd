using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace CarShareAd.AdvertisementsSettings
{
    public interface IAdvertisementSettingAppService : ICrudAppService<
        AdvertisementSettingDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateAdvertisementSettingDto>
    { }
}
