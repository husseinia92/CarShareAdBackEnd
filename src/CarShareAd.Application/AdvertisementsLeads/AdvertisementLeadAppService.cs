using CarShareAd.AdvertisementLeads;
using CarShareAd.Permissions;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.AdvertisementsLeads
{
    [Authorize(CarShareAdPermissions.AdvertisementsLeads.Default)]
    public class AdvertisementLeadAppService(IRepository<AdvertisementLead, Guid> repository) :
    CrudAppService<
        AdvertisementLead,
        AdvertisementLeadDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateAdvertisementLeadDto>(repository),
    IAdvertisementLeadAppService
    {
    }
}
