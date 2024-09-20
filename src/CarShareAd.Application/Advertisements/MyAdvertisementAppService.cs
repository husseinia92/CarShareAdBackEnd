using CarShareAd.AdvertisementLeads;
using CarShareAd.Enums;
using CarShareAd.Permissions;
using CarShareAd.Utilities;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace CarShareAd.Advertisements
{
    [Authorize(CarShareAdPermissions.MyAdvertisements.Default)]
    public class MyAdvertisementAppService :
    CrudAppService<
        Advertisement,
        AdvertisementDto,
        Guid,
        AdvertisementSearchFilterDto,
        object>,
    IMyAdvertisementAppService
    {
        private readonly IRepository<Advertisement> _advertisementsRepository;
        private readonly ICurrentUser _currentUser;

        public MyAdvertisementAppService(IRepository<Advertisement, Guid> advertisementsRepository, ICurrentUser currentUser)
            : base(advertisementsRepository)
        {
            GetPolicyName = CarShareAdPermissions.MyAdvertisements.Default;
            _advertisementsRepository = advertisementsRepository;
            _currentUser = currentUser;
        }

        [Authorize(CarShareAdPermissions.MyAdvertisements.Default)]
        public override async Task<PagedResultDto<AdvertisementDto>> GetListAsync(AdvertisementSearchFilterDto input)
        {
            if (!_currentUser.IsInRole("admin") && !input.IsFilteringByAdvertiser)
            {
                throw new NotAuthorizedException();
            }

            GeneralUtility utility = new();

            var queryable = await _advertisementsRepository.WithDetailsAsync(s => s.Advertiser);
            var query = queryable
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
                    adv => adv.Name.ToLower().Contains(input.Filter!.Trim().ToLower()))
                .WhereIf(input.IsFilteringByAdvertiser, adv => adv.AdvertiserId == input.AdvertiserId)
                .WhereIf((AdvertisementStatus)input.AdvertisementStatus == AdvertisementStatus.NotStarted,
                 adv => DateTime.Now < adv.StartDate)
                .WhereIf((AdvertisementStatus)input.AdvertisementStatus == AdvertisementStatus.Expired,
                 adv => DateTime.Now > adv.EndDate)
                .WhereIf((AdvertisementStatus)input.AdvertisementStatus == AdvertisementStatus.Active,
                 adv => DateTime.Now >= adv.StartDate && DateTime.Now <= adv.EndDate)
                .WhereIf(input.IsFilteringByStartDate, adv => adv.StartDate >= input.StartDate)
                .WhereIf(input.IsFilteringByEndDate, adv => adv.EndDate <= input.EndDate)
                .WhereIf(input.IsFilteringByAdvertisementId, adv => adv.Id == input.Id)
                .OrderBy(adv => input.Sorting ?? nameof(Advertisement.CreationTime).ToLower());

            var advertisements = await AsyncExecuter.ToListAsync(query.PageBy(input));
            var advertisementsDto = new PagedResultDto<AdvertisementDto>
            {
                Items = ObjectMapper.Map<List<Advertisement>, List<AdvertisementDto>>(advertisements),
                TotalCount = await AsyncExecuter.CountAsync(input.IsAnyFilterApplied ? query : queryable)
            };
            advertisementsDto.Items = await utility.OrderListAsync(advertisementsDto, input!.Sorting!);

            return advertisementsDto;
        }
    }
}
