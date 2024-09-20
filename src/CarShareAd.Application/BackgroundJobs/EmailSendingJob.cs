using System;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.TextTemplating;
using Volo.Abp.Emailing;
using CarShareAd.Advertisements;
using Volo.Abp.Domain.Repositories;
using CarShareAd.Advertisers;
using Microsoft.Extensions.Configuration;
using CarShareAd.Emailing;
using CarShareAd.Tablets;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using CarShareAd.Dashboard;
using Microsoft.IdentityModel.Tokens;

namespace CarShareAd.BackgroundJobs
{
    public class EmailSendingJob : IBackgroundJob<object>
    {
        private readonly IEmailSender _emailSender;
        private readonly ITemplateRenderer _templateRenderer;
        private readonly IRepository<Advertisement> _advertisementRepository;
        private readonly IRepository<Advertiser> _advertiserRepository;
        private readonly IConfiguration _configuration;
        private readonly IDashboardAppService _dashboardAppService;

        public EmailSendingJob(IEmailSender emailSender, ITemplateRenderer templateRenderer,
            IRepository<Advertisement> advertisementRepository,
            IRepository<Advertiser> advertiserRepository,
            IConfiguration configuration,
            IDashboardAppService dashboardAppService)
        {
            _emailSender = emailSender;
            _templateRenderer = templateRenderer;
            _advertisementRepository = advertisementRepository;
            _advertiserRepository = advertiserRepository;
            _configuration = configuration;
            _dashboardAppService = dashboardAppService;
        }

        public void Execute(object args)
        {
            DateTime current = DateTime.Now;
            var startingAds = _advertisementRepository.GetListAsync(e => e.IsDeleted == false &&
                current >= e.StartDate && current <= e.EndDate && e.NotifyStart == false &&
                e.IsDemo == false).Result;

            foreach (var ad in startingAds)
            {
                var advertiser = _advertiserRepository.GetAsync(e => e.Id == ad.AdvertiserId).Result;

                var model = new
                {
                    title = "Subscription Started",
                    name = advertiser.Name,
                    adname = ad.Name,
                    adstartdate = ad.StartDate.ToLongDateString(),
                    adurl = $"{_configuration["App:SelfUrl"]!}" +
                        $"/Redirects/Redirect?ReturnUrl=/index?id={ad.Id}"
                };
                var text = _templateRenderer.RenderAsync(EmailTemplates.SubscriptionStart, model).Result;
                _emailSender.SendAsync(advertiser.Email, model.title, text);

                ad.NotifyStart = true;
                ad.LastModificationTime = DateTime.Now;
                var result = _advertisementRepository.UpdateAsync(ad, true).Result;
            }

            var endedAds = _advertisementRepository.GetListAsync(e => e.IsDeleted == false &&
                current > e.EndDate && e.NotifyEnd == false && e.IsDemo == false).Result;

            foreach (var ad in endedAds)
            {
                var advertiser = _advertiserRepository.GetAsync(e => e.Id == ad.AdvertiserId).Result;
                var statistics = _dashboardAppService.GetAdvertisementStatisticsAsync(ad.Id, ad.StartDate, ad.EndDate).Result;
                if (statistics != null)
                {
                    TimeSpan time = TimeSpan.FromSeconds(statistics.TotalAdTimeInSeconds);
                    statistics.FormattedTotalAdTime = $"{(int)time.TotalHours} hours";
                }

                var model = new
                {
                    title = "Subscription Expired",
                    name = advertiser.Name,
                    adname = ad.Name,
                    adstartdate = ad.StartDate.ToLongDateString(),
                    adenddate = ad.EndDate.ToLongDateString(),
                    portalurl = $"{_configuration["App:SelfUrl"]!}" +
                        $"/Redirects/Redirect?ReturnUrl=/myadvertisements?id={ad.Id}",
                    totalvehicles = statistics!.TotalNumberOfVehicles,
                    totaladcount = statistics.TotalAdDisplay,
                    totaladtime = statistics.FormattedTotalAdTime,
                    totalleadscount = statistics.LeadScanCountOverall,
                    totalvoucherscans = statistics.VoucherScanCountOverall,
                    totalvoucherdownloads = statistics.TotalVoucherDownloads,
                    totalurlscan = statistics.LeadScanCountOverall
                };
                var text = _templateRenderer.RenderAsync(EmailTemplates.SubscriptionExpired, model).Result;
                _emailSender.SendAsync(advertiser.Email, model.title, text);

                ad.NotifyEnd = true;
                ad.LastModificationTime = DateTime.Now;
                var result = _advertisementRepository.UpdateAsync(ad, true).Result;
            }
        }
    }
}
