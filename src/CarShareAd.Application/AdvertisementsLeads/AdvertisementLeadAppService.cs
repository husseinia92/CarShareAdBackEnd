using CarShareAd.AdvertisementLeads;
using CarShareAd.Advertisements;
using CarShareAd.Advertisers;
using CarShareAd.Emailing;
using CarShareAd.Permissions;
using CarShareAd.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Emailing;
using Volo.Abp.TextTemplating;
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
        private readonly ITemplateRenderer _templateRenderer;
        private readonly IEmailSender _emailSender;
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;
        private readonly IConfiguration _configuration;
        private readonly IRepository<AdvertisementLead> _advertisementLeadRepository;
        private readonly IAdvertisementAppService _advertisementAppService;
        private readonly IRepository<Volo.Abp.Identity.IdentityUser, Guid> _identityUserRepository;

        public AdvertisementLeadAppService(IRepository<AdvertisementLead, Guid> repository,
            IRepository<Advertisement> advertisementRepository, ICurrentUser currentUser,
            IRepository<Advertiser> advertiserRepository, ITemplateRenderer templateRenderer,
            IEmailSender emailSender, IStringLocalizer<Localization.CarShareAdResource> stringLocalizer,
            IConfiguration configuration, IRepository<AdvertisementLead> advertisementLeadRepository,
            IAdvertisementAppService advertisementAppService,
            IRepository<Volo.Abp.Identity.IdentityUser, Guid> identityUserRepository) 
            : base(repository)
        {
            GetPolicyName = CarShareAdPermissions.AdvertisementsLeads.Default;
            GetListPolicyName = CarShareAdPermissions.AdvertisementsLeads.Default;
            UpdatePolicyName = CarShareAdPermissions.AdvertisementsLeads.Edit;
            DeletePolicyName = CarShareAdPermissions.AdvertisementsLeads.Delete;
            CreatePolicyName = CarShareAdPermissions.AdvertisementsLeads.Create;
            _advertisementRepository = advertisementRepository;
            _currentUser = currentUser;
            _advertiserRepository = advertiserRepository;
            _templateRenderer = templateRenderer;
            _emailSender = emailSender;
            _stringLocalizer = stringLocalizer;
            _configuration = configuration;
            _advertisementLeadRepository = advertisementLeadRepository;
            _advertisementAppService = advertisementAppService;
            _identityUserRepository = identityUserRepository;
        }

        [AllowAnonymous]
        public async Task<bool> AddLead(AddLeadDto input, Guid advertisementId, string notes)
        {
            var advertisement = await _advertisementRepository.FirstOrDefaultAsync(e => e.Id == advertisementId);
            if (advertisement == null) 
                return false;
            var leadEntity = ObjectMapper.Map<AddLeadDto, AdvertisementLead>(input);
            leadEntity.AdvertisementId = advertisementId;
            leadEntity.Notes = notes;
            var insertedLead = await Repository.InsertAsync(leadEntity, true);
            var advertiser = await _advertiserRepository.FirstOrDefaultAsync(e => e.Id == advertisement.AdvertiserId);
            if (insertedLead == null 
                || advertiser == null 
                || string.IsNullOrWhiteSpace(advertiser.Email))
                return false;
  
            string portalUrl = $"{_configuration["App:SelfUrl"]!}" +
                $"/Redirects/Redirect?ReturnUrl=/AdvertisementsLeads?id={insertedLead.Id}";

            var model = new
            {
                adname = advertisement.Name,
                advertiser = advertiser.Name,
                name = input.LeadName,
                email = input.LeadEmailAddress,
                phone = input.LeadPhoneNumber,
                notes,
                portal = portalUrl,
                currentyear = Convert.ToString(DateTime.Now.Year),
                advylogo = $"{_configuration["App:SelfUrl"]}{_configuration.GetSection("DefaultLogoPath").Value!}"
            };
            bool isEmailSent = true;
            string subject = $"New advertisement ({advertisement.Name}) lead";
            var body = await _templateRenderer.RenderAsync(EmailTemplates.NewLead, model);

            //string sender = _configuration["Smtp:From"]!;
            //string senderDsiplayName = _configuration["Smtp:FromDisplayName"]!;
            //MailMessage mailMessage = new()
            //{
            //    Body = body,
            //    IsBodyHtml = true,
            //    From = new MailAddress(sender, senderDsiplayName),
            //    Sender = new MailAddress(sender, senderDsiplayName),
            //    Subject = subject
            //};
            //mailMessage.To.Add(advertiser.Email);
            //isEmailSent = await ElasticEmailSender.SendEmailAsync(mailMessage);

            try
            {
                await _emailSender.SendAsync(advertisement.EnableLeadFormEmail!, subject, body, true,
                    new AdditionalEmailSendingArgs()
                    {
                        CC = [.. _configuration.GetSection("AdminNotificationEmails").Value!.Split(',')]
                    });
            }
            catch (Exception)
            {
                isEmailSent = false;
            }
            var theLead = await Repository.FirstOrDefaultAsync(e => e.Id == insertedLead.Id);
            if (theLead != null) theLead.IsEmailSent = isEmailSent;

            return true;
        }

        [Authorize(CarShareAdPermissions.AdvertisementsLeads.Default)]
        public override async Task<PagedResultDto<AdvertisementLeadDto>> GetListAsync(AdvertisementLeadSearchFilterDto input)
        {
            PagedResultDto<AdvertisementLeadDto> leadsDto = new();
            List<Guid> adsIds = [];
            bool isAdmin = _currentUser.IsInRole("admin");

            if (input.IsFilteringByEndDate && input.IsFilteringByStartDate)
            {
                if (input.StartDate > input.EndDate)
                {
                    throw new WrongEndDateException();
                }
            }

            if (!isAdmin)
            {
                var user = await _identityUserRepository.GetAsync(_currentUser.Id.GetValueOrDefault());

                if (user?.ExtraProperties is not { Count: > 0 })
                {
                    throw new NotAuthorizedException();
                }

                if (!user.ExtraProperties.TryGetValue("AdvertiserId", out var advIdObj) ||
                    !Guid.TryParse(advIdObj?.ToString(), out var advertiserId))
                {
                    throw new NotAuthorizedException();
                }

                var advertiser = await _advertiserRepository.FirstOrDefaultAsync(e => e.Id == advertiserId);

                if (advertiser == null || advertiser.Id != input.AdvertiserId)
                {
                    throw new NotAuthorizedException();
                }
            }

            var allAds = await _advertisementAppService.GetAllAdvertisementsIncludingDeletedAsync(isAdmin ? null : input.AdvertiserId);
            adsIds = allAds.Select(e => e.Id).ToList();

            bool isLeadBelongsToAdvertiser = false;
            if (input.IsFilteringByLeadId)
            {
                if (!isAdmin)
                {
                    foreach (var adId in adsIds)
                    {
                        List<Guid> adLeadIds = _advertisementLeadRepository
                            .GetListAsync(e => e.AdvertisementId == adId)
                            .Result
                            .Select(e => e.Id)
                            .ToList();
                        if (adLeadIds.Contains(input.Id))
                        {
                            isLeadBelongsToAdvertiser = true;
                            break;
                        }
                    }
                }
                else
                {
                    isLeadBelongsToAdvertiser = true;
                }

                if (!isLeadBelongsToAdvertiser)
                {
                    throw new LeadDoesNotBelongsToAdvertiserException();
                }
            }

            var queryable = await Repository.GetQueryableAsync();
            var query = queryable
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
                    lead => lead.LeadName.ToLower().Contains(input.Filter!.ToLower())
                         || lead.PhoneNumber.ToLower().Contains(input.Filter.ToLower())
                         || lead.EmailAddress.ToLower().Contains(input.Filter.ToLower()))
                .WhereIf(input.IsFilteringByAdvertisement, lead => lead.AdvertisementId == input.AdvertisementId)
                .WhereIf(input.IsFilteringByAdvertiser || isAdmin, lead => adsIds.Contains(lead.AdvertisementId))
                .WhereIf(input.IsFilteringByStartDate, lead => lead.CreationTime >=  input.StartDate)
                .WhereIf(input.IsFilteringByEndDate, lead => lead.CreationTime <= input.EndDate)
                .WhereIf(input.IsFilteringByLeadId, lead => lead.Id == input.Id)
                .OrderBy(input.Sorting!);
                
            var count = await AsyncExecuter.CountAsync(input.IsAnyFilterApplied ? query : queryable);
            var leadsList = await AsyncExecuter.ToListAsync(query.PageBy(input));
            leadsDto.Items = ObjectMapper.Map<List<AdvertisementLead>, List<AdvertisementLeadDto>>(leadsList);
            leadsDto.TotalCount = count;

            List<AdvertisementLeadDto> orderedLeads = [];
            orderedLeads = GeneralUtility.OrderList(leadsDto, input.Sorting!);
            leadsDto.Items = orderedLeads;

            return leadsDto;
        }
    }
}
