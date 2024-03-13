using CarShareAd.AdvertisementLeads;
using CarShareAd.Advertisements;
using CarShareAd.Advertisers;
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

namespace CarShareAd.AdvertisementsLeads
{
    [Authorize(CarShareAdPermissions.AdvertisementsLeads.Default)]

    public class AdvertisementLeadAppService :
    CrudAppService<
        AdvertisementLead,
        AdvertisementLeadDto,
        Guid,
        AdvertisementLeadSearchFilterDto,
        CreateUpdateAdvertisementLeadDto>,
    IAdvertisementLeadAppService
    {
        private readonly IRepository<Advertisement> _advertisementRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IRepository<Advertiser> _advertiserRepository;

        public AdvertisementLeadAppService(IRepository<AdvertisementLead, Guid> repository,
            IRepository<Advertisement> advertisementRepository, ICurrentUser currentUser,
            IRepository<Advertiser> advertiserRepository) : base(repository)
        {
            GetPolicyName = CarShareAdPermissions.AdvertisementsLeads.Default;
            GetListPolicyName = CarShareAdPermissions.AdvertisementsLeads.Default;
            UpdatePolicyName = CarShareAdPermissions.AdvertisementsLeads.Edit;
            DeletePolicyName = CarShareAdPermissions.AdvertisementsLeads.Delete;
            CreatePolicyName = CarShareAdPermissions.AdvertisementsLeads.Create;
            _advertisementRepository = advertisementRepository;
            _currentUser = currentUser;
            _advertiserRepository = advertiserRepository;
        }

        [Authorize(CarShareAdPermissions.AdvertisementsLeads.Default)]
        public override async Task<PagedResultDto<AdvertisementLeadDto>> GetListAsync(AdvertisementLeadSearchFilterDto input)
        {
            PagedResultDto<AdvertisementLeadDto> leadsDto = new();
            List<Guid> adsIds = [];
            bool isAdmin = false;

            if (!_currentUser.IsInRole("admin"))
            {
                var advertiser = await _advertiserRepository
                    .GetAsync(e => e.Email.ToLower() == _currentUser.UserName.ToLower());
                if (advertiser == null || advertiser.Id != input.AdvertiserId)
                {
                    throw new NotAuthorizedException();
                }
            }
            else
            {
                isAdmin = true;
            }

            adsIds = (await _advertisementRepository
                .GetListAsync(e => isAdmin || e.AdvertiserId == input.AdvertiserId))
                .Select(ad => ad.Id)
                .ToList();

            var queryable = await Repository.GetQueryableAsync();
            var query = queryable
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
                    lead => lead.LeadName.ToLower().Contains(input.Filter.ToLower())
                         || lead.PhoneNumber.ToLower().Contains(input.Filter.ToLower())
                         || lead.EmailAddress.ToLower().Contains(input.Filter.ToLower()))
                .WhereIf(input.IsFilteringByAdvertisement, lead => lead.AdvertisementId == input.AdvertisementId)
                .WhereIf(input.IsFilteringByAdvertiser || isAdmin, lead => adsIds.Contains(lead.AdvertisementId))
                .OrderBy(tablet => input.Sorting ?? nameof(AdvertisementLead.CreationTime).ToLower())
                .PageBy(input);


            var count = await AsyncExecuter
                .CountAsync(input.IsAnyFilterApplied ? queryable : query);
            var leadsList = await AsyncExecuter.ToListAsync(query);
            leadsDto.Items = ObjectMapper.Map<List<AdvertisementLead>, List<AdvertisementLeadDto>>(leadsList);
            leadsDto.TotalCount = count;

            List<AdvertisementLeadDto> orderedLeads = [];
            GeneralUtility utility = new();
            orderedLeads = await utility.OrderListAsync(leadsDto, input.Sorting);
            leadsDto.Items = orderedLeads;

            return leadsDto;
        }
    }
}
