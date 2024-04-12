using CarShareAd.Advertisements;
using CarShareAd.AdvertisementsSettings;
using CarShareAd.Advertisers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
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
        private readonly IRepository<Advertisement> _advertisementRepository;
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;
        public List<SelectListItem> Advertisements { get; set; } = [];

        public IndexModel(ICurrentUser currentUser, IRepository<Advertiser> advertiserRepository,
            IRepository<Advertisement> advertisementRepository,
            IStringLocalizer<Localization.CarShareAdResource> stringLocalizer)
        {
            _currentUser = currentUser;
            _advertiserRepository = advertiserRepository;
            _advertisementRepository = advertisementRepository;
            _stringLocalizer = stringLocalizer;
        }

        public async Task OnGetAsync()
        {
            List<Advertisement> advertisements = [];
            if (_currentUser.IsInRole("admin"))
            {
                advertisements = await _advertisementRepository.GetListAsync();
            }
            else
            {
                if (!string.IsNullOrEmpty(_currentUser.UserName)) 
                {
                    var advertiser = await _advertiserRepository.GetAsync(e => e.Email.ToLower() == _currentUser.UserName.ToLower());
                    AdvertiserId = advertiser.Id;
                    advertisements = await _advertisementRepository
                        .GetListAsync(e => e.AdvertiserId == advertiser.Id && !e.IsDeleted);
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
