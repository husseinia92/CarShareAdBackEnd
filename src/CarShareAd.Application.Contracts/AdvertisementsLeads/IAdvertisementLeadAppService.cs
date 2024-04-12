using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace CarShareAd.AdvertisementsLeads
{
    public interface IAdvertisementLeadAppService : ICrudAppService< 
            AdvertisementLeadDto, 
            Guid,
            AdvertisementLeadSearchFilterDto, 
            CreateUpdateAdvertisementLeadDto> 
    {
        Task<bool> AddLead(AddLeadDto input, Guid advertisementId, string notes);
        Task<string> GetAdvertiserName(Guid advertisementId);
    }
}


