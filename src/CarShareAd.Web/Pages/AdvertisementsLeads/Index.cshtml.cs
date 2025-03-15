using CarShareAd.AdvertisementLeads;
using CarShareAd.Advertisements;
using CarShareAd.Advertisers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace CarShareAd.Web.Pages.AdvertisementsLeads
{
    public class IndexModel : CarShareAdPageModel
    {
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid AdvertisementId { get; set; }
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid AdvertiserId { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime LeadStartDate { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime LeadEndDate { get; set; }
        private readonly ICurrentUser _currentUser;
        private readonly IRepository<Advertiser> _advertiserRepository;
        private readonly IAdvertisementAppService _advertisementAppService;
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;
        public List<SelectListItem> Advertisements { get; set; } = [];
        private readonly IRepository<Volo.Abp.Identity.IdentityUser, Guid> _identityUserRepository;

        public IndexModel(ICurrentUser currentUser, IRepository<Advertiser> advertiserRepository,
            IAdvertisementAppService advertisementAppService,
            IStringLocalizer<Localization.CarShareAdResource> stringLocalizer,
            IRepository<Volo.Abp.Identity.IdentityUser, Guid> identityUserRepository)
        {
            _currentUser = currentUser;
            _advertiserRepository = advertiserRepository;
            _advertisementAppService = advertisementAppService;
            _stringLocalizer = stringLocalizer;
            _identityUserRepository = identityUserRepository;
        }

        public async Task OnGetAsync()
        {
            List<AdvertisementDto> advertisements = [];
            if (_currentUser.IsInRole("admin"))
            {
                advertisements = await _advertisementAppService.GetAllAdvertisementsIncludingDeletedAsync(null);
            }
            else
            {
                var user = await _identityUserRepository.GetAsync(_currentUser.Id.GetValueOrDefault());

                if (user != null && user?.ExtraProperties is { Count: > 0 } &&
                    user.ExtraProperties.TryGetValue("AdvertiserId", out var advIdObj) &&
                    Guid.TryParse(advIdObj?.ToString(), out var advertiserId))
                {
                    var advertiser = await _advertiserRepository.FirstOrDefaultAsync(e => e.Id == advertiserId);

                    if (advertiser != null)
                    {
                        AdvertiserId = advertiser.Id;
                        advertisements = await _advertisementAppService.GetAllAdvertisementsIncludingDeletedAsync(advertiser.Id);
                    }
                }
            }

            var cts = new CancellationTokenSource();
            ParallelOptions parallelOptions = new()
            {
                MaxDegreeOfParallelism = 1,
                CancellationToken = cts.Token
            };

            Advertisements.Add(new SelectListItem()
            {
                Value = Guid.Empty.ToString(),
                Selected = true,
                Text = advertisements.Count > 0
                    ? _stringLocalizer.GetString("AllAdvertisementsSelectItem")
                    : _stringLocalizer.GetString("NoAdvertisementsSelectItem")
            });
            await Parallel.ForEachAsync(advertisements, parallelOptions, async (advertisement, ct) =>
            {
                var advertisementItem = new SelectListItem()
                {
                    Value = Convert.ToString(advertisement.Id),
                    Text = advertisement.Name
                };
                Advertisements.Add(advertisementItem);
            });
        }
    }
}
