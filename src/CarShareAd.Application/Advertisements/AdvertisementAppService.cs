using CarShareAd.Permissions;
using Microsoft.AspNetCore.Authorization;
using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Advertisements
{
    [Authorize(CarShareAdPermissions.Advertisements.Default)]
    public class AdvertisementAppService  :
        CrudAppService<
            Advertisement,
            AdvertisementDto,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateAdvertisementDto>, 
        IAdvertisementAppService
    {
        public AdvertisementAppService(IRepository<Advertisement, Guid> repository) 
            : base(repository)
        {

        }
    }
}
