using CarShareAd.AdvertisementLeads;
using CarShareAd.Advertisements;
using CarShareAd.Advertisers;
using CarShareAd.Permissions;
using CarShareAd.Tablets;
using CarShareAd.Utilities;
using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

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

        public AdvertisementLeadAppService(IRepository<AdvertisementLead, Guid> repository,
            IRepository<Advertisement> advertisementRepository) : base(repository)
        {
            GetPolicyName = CarShareAdPermissions.AdvertisementsLeads.Default;
            GetListPolicyName = CarShareAdPermissions.AdvertisementsLeads.Default;
            UpdatePolicyName = CarShareAdPermissions.AdvertisementsLeads.Edit;
            DeletePolicyName = CarShareAdPermissions.AdvertisementsLeads.Delete;
            CreatePolicyName = CarShareAdPermissions.AdvertisementsLeads.Create;
            _advertisementRepository = advertisementRepository;
        }

        [Authorize(CarShareAdPermissions.AdvertisementsLeads.Default)]
        public override async Task<PagedResultDto<AdvertisementLeadDto>> GetListAsync(AdvertisementLeadSearchFilterDto input)
        {
            PagedResultDto<AdvertisementLeadDto> leadsDto = new();
            List<Guid> advertiserAds = [];
            List<string> adsNames = [];
            if (input.IsFilteringByAdvertiser)
            {
                var advertisements = await _advertisementRepository
                    .GetListAsync(e => e.AdvertiserId == input.AdvertiserId);
                foreach (var advertisement in advertisements)
                {
                    advertiserAds.Add(advertisement.Id);
                }
            }

            var allAds = await _advertisementRepository.GetListAsync();
            foreach (var advertisement in allAds)
            {
                adsNames.Add(advertisement.Name.ToLower());
            }

            var queryable = await Repository.GetQueryableAsync();
            var query = queryable
            .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
            lead => lead.LeadName.ToLower().Contains(input.Filter.ToLower())
            || lead.PhoneNumber.ToLower().Contains(input.Filter.ToLower())
            || lead.EmailAddress.ToLower().Contains(input.Filter.ToLower())
            || adsNames.Contains(input.Filter.ToLower()))
            .WhereIf(input.IsFilteringByAdvertiser, lead => advertiserAds.Contains(input.AdvertisementId))
            .WhereIf(input.IsFilteringByAdvertisement, lead => lead.AdvertisementId == input.AdvertisementId)
            .OrderBy(tablet => input.Sorting ?? nameof(AdvertisementLead.CreationTime).ToLower())
            .PageBy(input);

            var count = await AsyncExecuter
                .CountAsync(input.IsAnyFilterApplied ? queryable : query);
            var leadsList = await AsyncExecuter.ToListAsync(query);
            var result = ObjectMapper.Map<List<AdvertisementLead>, List<AdvertisementLeadDto>>(leadsList);

            var cts = new CancellationTokenSource();
            ParallelOptions parallelOptions = new()
            {
                MaxDegreeOfParallelism = 1,
                CancellationToken = cts.Token
            };

            await Parallel.ForEachAsync(result, parallelOptions, async (leadDto, ct) =>
            {
                var ad = await _advertisementRepository
                    .FirstOrDefaultAsync(e => e.Id == Guid.Parse(leadDto.AdvertisementName));
                if (ad != null)
                {
                    leadDto.AdvertisementName = ad.Name;
                }
            });

            leadsDto.Items = result;
            leadsDto.TotalCount = count;

            List<AdvertisementLeadDto> orderedLeads = [];
            GeneralUtility utility = new();
            orderedLeads = await utility.OrderListAsync(leadsDto, input.Sorting);
            leadsDto.Items = orderedLeads;

            return leadsDto;
        }
    }
}
