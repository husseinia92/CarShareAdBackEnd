using System;
using System.Threading.Tasks;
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
    }
}


