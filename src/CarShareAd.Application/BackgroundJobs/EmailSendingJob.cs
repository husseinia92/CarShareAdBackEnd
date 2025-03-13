using System;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.TextTemplating;
using Volo.Abp.Emailing;
using CarShareAd.Advertisements;
using Volo.Abp.Domain.Repositories;
using CarShareAd.Advertisers;
using Microsoft.Extensions.Configuration;
using CarShareAd.Emailing;
using CarShareAd.Dashboard;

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
                    adstartdate = ad.StartDate.ToString("MMMM d, yyyy"),
                    adurl = $"{_configuration["App:SelfUrl"]!}" +
                        $"/Redirects/Redirect?ReturnUrl=/index?id={ad.Id}"
                };
                var text = _templateRenderer.RenderAsync(EmailTemplates.SubscriptionStart, model).Result;
                _emailSender.SendAsync(advertiser.Email, model.title, text, true,
                 new AdditionalEmailSendingArgs()
                {
                     CC = [.. _configuration.GetSection("AdminNotificationEmails").Value!.Split(',')]
                });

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
                    title = $"Advertisement ({ad.Name}) has been expired",
                    name = advertiser.Name,
                    adname = ad.Name,
                    adstartdate = ad.StartDate.ToString("MMMM d, yyyy"),
                    adenddate = ad.EndDate.ToString("MMMM d, yyyy"),
                    portalurl = $"{_configuration["App:SelfUrl"]!}" +
                        $"/Redirects/Redirect?ReturnUrl=/myadvertisements?id={ad.Id}",
                    totalvehicles = statistics!.TotalNumberOfVehicles,
                    totaladcount = statistics.TotalAdDisplay,
                    totaladtime = statistics.FormattedTotalAdTime,
                    totalleadscount = statistics.IsLeadFeatureDisabled && statistics.LeadScanCountOverall == 0 ? "Service disabled" : Convert.ToString(statistics.LeadScanCountOverall),
                    totalvoucherscans = statistics.IsVoucherFeatureDisabled && statistics.VoucherScanCountOverall == 0 ? "Service disabled" : Convert.ToString(statistics.VoucherScanCountOverall),
                    totalvoucherdownloads = statistics.IsVoucherFeatureDisabled && statistics.TotalVoucherDownloads == 0 ? "Service disabled" : Convert.ToString(statistics.TotalVoucherDownloads),
                    totalurlscan = statistics.IsExternalResourceURLFeatureDisabled && statistics.ExternalUrlScanCountOverall == 0 ? "Service disabled" : Convert.ToString(statistics.ExternalUrlScanCountOverall),
                    currentyear = Convert.ToString(DateTime.Now.Year),
                    advylogo = $"{_configuration["App:SelfUrl"]}{_configuration.GetSection("DefaultLogoPath").Value!}"
                };
                var text = _templateRenderer.RenderAsync(EmailTemplates.SubscriptionExpired, model).Result;
                _emailSender.SendAsync(advertiser.Email, model.title, text, true,
                new AdditionalEmailSendingArgs()
                {
                    CC = [.. _configuration.GetSection("AdminNotificationEmails").Value!.Split(',')]
                });

                ad.NotifyEnd = true;
                ad.LastModificationTime = DateTime.Now;
                var result = _advertisementRepository.UpdateAsync(ad, true).Result;
            }
        }
    }
}
