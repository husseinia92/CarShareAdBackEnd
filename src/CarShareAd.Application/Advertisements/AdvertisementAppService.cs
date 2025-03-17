using CarShareAd.Permissions;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using System.IO;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.BlobStoring;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Uow;
using CarShareAd.Advertisers;
using CarShareAd.Utilities;
using CarShareAd.Enums;
using Microsoft.AspNetCore.Http;
using CarShareAd.Firebase.Contracts;
using Microsoft.Extensions.Configuration;
using CarShareAd.AdvertisementsFiles;
using Volo.Abp;
using Volo.Abp.Data;
using CarShareAd.Notification;
using CarShareAd.Tablets;
using CarShareAd.Vehicles;
using Microsoft.EntityFrameworkCore;
using CarShareAd.Emailing;
using Volo.Abp.TextTemplating;
using Volo.Abp.Emailing;

namespace CarShareAd.Advertisements
{
    [Authorize(CarShareAdPermissions.Advertisements.Default)]
    public class AdvertisementAppService :
        CrudAppService<
            Advertisement,
            AdvertisementDto,
            Guid,
            AdvertisementSearchFilterDto,
            CreateAdvertisementDto, UpdateAdvertisementDto>,
        IAdvertisementAppService
    {
        private readonly IBlobContainer<AdvertisementContainer> _blobAdvertisementContainer;
        private readonly IBlobContainer<AdvertiserContainer> _blobAdvertiserContainer;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IRepository<Advertisement, Guid> _advertisementRepository;
        private readonly IRepository<Advertiser, Guid> _advertiserRepository;
        private readonly IAdvertiserAppService _advertiserAppService;
        private readonly IFirebaseCMService _firebaseCMService;
        private readonly IConfiguration _configuration;
        private readonly IAdvertisementFileService _advertisementFileService;
        private readonly IDataFilter _dataFilter;
        private readonly IRepository<Tablet, Guid> _tabletRepository;
        private readonly IRepository<Vehicle, Guid> _vehicleRepository;
        private readonly IEmailSender _emailSender;
        private readonly ITemplateRenderer _templateRenderer;

        public AdvertisementAppService(IRepository<Advertisement, Guid> advertisementRepository,
            IBlobContainer<AdvertisementContainer> blobAdvertisementContainer,
            IUnitOfWorkManager unitOfWorkManager,
            IBlobContainer<AdvertiserContainer> blobAdvertiserContainer,
            IRepository<Advertiser, Guid> advertiserRepository,
            IAdvertiserAppService advertiserAppService,
            IFirebaseCMService firebaseCMService,
            IConfiguration configuration,
            IAdvertisementFileService advertisementFileService,
            IDataFilter dataFilter,
            IRepository<Tablet, Guid> tabletRepository,
            IRepository<Vehicle, Guid> vehicleRepository,
            IEmailSender emailSender,
            ITemplateRenderer templateRenderer)
            : base(advertisementRepository)
        {
            _blobAdvertisementContainer = blobAdvertisementContainer;
            _unitOfWorkManager = unitOfWorkManager;
            _advertisementRepository = advertisementRepository;
            _blobAdvertiserContainer = blobAdvertiserContainer;
            _advertiserRepository = advertiserRepository;
            _advertiserAppService = advertiserAppService;
            _firebaseCMService = firebaseCMService;
            _configuration = configuration;
            _advertisementFileService = advertisementFileService;
            _dataFilter = dataFilter;
            _tabletRepository = tabletRepository;
            _vehicleRepository = vehicleRepository;
            _emailSender = emailSender;
            _templateRenderer = templateRenderer;
        }

        [Authorize(CarShareAdPermissions.Advertisements.Create)]
        public override async Task<AdvertisementDto> CreateAsync(CreateAdvertisementDto input)
        {
            ValidateAdvertisementFileType(input.AdvertismentType, input.AdvertisementFile);
            ValidateAdvertisementDates(input.StartDate, input.EndDate);
            if (input.Duration <= 0)
            {
                throw new ChooseAdvertisementDurationException();
            }
            if (input.EnableVoucher)
            {
                ValidateVoucherFile(input.VoucherFile!);
            }
            if (input.EnableLeadForm == false)
            {
                input.EnableLeadFormEmail = "";
            }
            if (input.EnableExternalResourceURL == false)
            {
                input.ExternalResourceURL = "";
            }

            bool isVoucherEnabled = false;
            if (input.EnableVoucher && input.VoucherFile != null
                && input.VoucherFile.Length > 0)
            {
                input.VoucherFileName = input.VoucherFile.FileName;
                isVoucherEnabled = true;
            }

            var advertisement = await base.CreateAsync(input);
            using var stream = new MemoryStream();
            input.AdvertisementFile.CopyTo(stream);
            var bytes = stream.ToArray();
            await _advertisementFileService.SaveFileAsync(advertisement.Id, bytes,
                "_advertisement", input.AdvertisementFile.FileName);
            if (isVoucherEnabled)
            {
                using var voucherStream = new MemoryStream();
                input.VoucherFile!.CopyTo(voucherStream);
                var voucherBytes = voucherStream.ToArray();
                await _advertisementFileService.SaveFileAsync(advertisement.Id,
                    voucherBytes, "_voucher", input.VoucherFile.FileName);
            }

            if (advertisement.AdvertisementStatus == AdvertisementStatus.Active)
            {
                var notification = new EntityChangeNotification()
                {
                    Id = advertisement.Id,
                    EntityType = NotificationEntityType.Advertisement,
                    NotificationType = NotificationType.Create
                };
                string topic = advertisement.IsDemo
                    ? _configuration.GetSection("Firebase:DemoTopic").Value!
                    : _configuration.GetSection("Firebase:Topic").Value!;
                await _firebaseCMService.SendNotificationByTopic(topic, notification);

                if (!advertisement.IsDemo)
                {
                    var ad = await _advertisementRepository.GetAsync(advertisement.Id);
                    var advertiser = await _advertiserRepository.GetAsync(e => e.Id == ad.AdvertiserId);

                    var model = new
                    {
                        title = $"Advertisement ({ad.Name}) is starting now",
                        name = advertiser.Name,
                        adname = advertisement.Name,
                        adstartdate = advertisement.StartDate.ToLongDateString(),
                        adurl = $"{_configuration["App:SelfUrl"]!}" +
                        $"/Redirects/Redirect?ReturnUrl=/index?id={advertisement.Id}",
                        currentyear = Convert.ToString(DateTime.Now.Year),
                        advylogo = $"{_configuration["App:SelfUrl"]}{_configuration.GetSection("DefaultLogoPath").Value!}"
                    };
                    var text = _templateRenderer.RenderAsync(EmailTemplates.SubscriptionStart, model).Result;
                    await _emailSender.SendAsync(advertiser.Email, model.title, text, true,
                    new AdditionalEmailSendingArgs()
                        {
                            CC = [.. _configuration.GetSection("AdminNotificationEmails").Value!.Split(',')]
                        });
                    ad.NotifyStart = true;
                    var updateNotifyStart = await _advertisementRepository.UpdateAsync(ad, true);
                }
            }

            return advertisement;
        }

        [Authorize(CarShareAdPermissions.Advertisements.Edit)]
        public override async Task<AdvertisementDto> UpdateAsync(Guid id, UpdateAdvertisementDto input)
        {
            if (input.Duration <= 0)
            {
                throw new ChooseAdvertisementDurationException();
            }
            //ValidateAdvertisementDates(input.StartDate, input.EndDate);
            if (input.EnableVoucher && input.VoucherFile != null)
            {
                ValidateVoucherFile(input.VoucherFile);
            }

            var currentAdvertisement = await Repository.GetAsync(id);

            // Erase lead form email if the feature is disabled
            //if (input.EnableLeadForm == false)
            //{
            //    input.EnableLeadFormEmail = "";
            //}
            // Erase external resource URL if the feature is disabled
            //if (input.EnableExternalResourceURL == false)
            //{
            //    input.ExternalResourceURL = "";
            //}

            // Extend expiry and mark subscription canceled email as not sent
            if (input.EndDate > currentAdvertisement.EndDate && currentAdvertisement.NotifyEnd)
            {
                input.NotifyEnd = false;
            }

            bool isVoucherEnabled = false;
            if (input.EnableVoucher && input.VoucherFile != null && input.VoucherFile.Length > 0)
            {
                input.VoucherFileName = input.VoucherFile.FileName;
                isVoucherEnabled = true;
            }

            if (isVoucherEnabled)
            {
                string fileType = "_voucher";
                using var voucherStream = new MemoryStream();
                input.VoucherFile!.CopyTo(voucherStream);
                var voucherBytes = voucherStream.ToArray();
                var visibility = await CheckAdvertisementVisibilityFeatures(id);

                ArchiveFileDto archiveFileDto =
                    await _advertisementFileService.ArchiveFileAsync(id,
                         fileType, visibility.VoucherFileName);

                if (archiveFileDto.Success || !visibility.IsVoucherEnabled)
                {
                    FileBaseResponseDto deleteFileBaseResponseDto =
                        await _advertisementFileService.DeleteFileAsync(id, fileType,
                        visibility.VoucherFileName);

                    if (deleteFileBaseResponseDto.Success)
                    {
                        try
                        {
                            await _advertisementFileService.SaveFileAsync(id,
                                voucherBytes, fileType, input.VoucherFile.FileName);
                        }
                        catch (Exception)
                        {
                            if (archiveFileDto.Success)
                            {
                                await _advertisementFileService.RestoreFileAsync(id,
                                    fileType, visibility.VoucherFileName,
                                    archiveFileDto.RestoreIdentifier);
                            }

                            throw new UpdateAdvertisementVoucherRollbackException();
                        }
                    }
                }
            }

            var beforeUpdateAdvertisement = await base.GetAsync(id);
            var updatedAdvertisement = await base.UpdateAsync(id, input);

            if (IsNotificationRequired(beforeUpdateAdvertisement, updatedAdvertisement,
                out NotificationType notificationType))
            {
                var notification = new EntityChangeNotification()
                {
                    Id = updatedAdvertisement.Id,
                    EntityType = NotificationEntityType.Advertisement,
                    NotificationType = notificationType
                };
                string topic = updatedAdvertisement.IsDemo
                          ? _configuration.GetSection("Firebase:DemoTopic").Value!
                          : _configuration.GetSection("Firebase:Topic").Value!;
                await _firebaseCMService.SendNotificationByTopic(topic, notification);
            }

            return updatedAdvertisement;
        }

        [Authorize(CarShareAdPermissions.Advertisements.Default)]
        public override async Task<PagedResultDto<AdvertisementDto>> GetListAsync(AdvertisementSearchFilterDto input)
        {
            List<Advertisement> tabletAdvertisements = [];

            if (input.IsFilteringByTablet)
            {
                var tablet = await (await _tabletRepository.GetQueryableAsync())
                    .Include(t => t.Advertisements)
                        .ThenInclude(ad => ad.Advertiser)
                    .FirstOrDefaultAsync(t => t.Id == input.TabletId)
                    ?? throw new InvalidTabletIdException();

                tabletAdvertisements = tablet.Advertisements
                .Where(adv => DateTime.Now >= adv.StartDate && DateTime.Now <= adv.EndDate)
                .WhereIf(input.AdvertisementNatureType == (int)AdvertisementNatureType.Demo,
                adv => adv.IsDemo == true)
                .WhereIf(input.AdvertisementNatureType == (int)AdvertisementNatureType.Real,
                adv => adv.IsDemo == false)
                .WhereIf(input.IsFilteringByStartDate, adv => adv.StartDate >= input.StartDate)
                .WhereIf(input.IsFilteringByEndDate, adv => adv.EndDate <= input.EndDate)
                .ToList();
            }

            var queryable = await _advertisementRepository.WithDetailsAsync(s => s.Advertiser);
            var query = queryable
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
                    adv => adv.Name.ToLower().Contains(input.Filter!.Trim().ToLower()))
                .WhereIf(input.IsFilteringByAdvertiser, adv => adv.AdvertiserId == input.AdvertiserId)
                .WhereIf(input.IsFilteringByTablet, adv => tabletAdvertisements.Contains(adv))
                .WhereIf(input.AdvertisementNatureType == (int)AdvertisementNatureType.Demo,
                adv => string.IsNullOrWhiteSpace(input.Filter) ? adv.IsDemo == true :
                adv.IsDemo == true && adv.Name.ToLower().Contains(input.Filter!.Trim().ToLower()))
                .WhereIf(input.AdvertisementNatureType == (int)AdvertisementNatureType.Real,
                adv => string.IsNullOrWhiteSpace(input.Filter) ? adv.IsDemo == false :
                adv.IsDemo == false && adv.Name.ToLower().Contains(input.Filter!.Trim().ToLower()))
                .WhereIf((AdvertisementStatus)input.AdvertisementStatus == AdvertisementStatus.NotStarted,
                adv => DateTime.Now < adv.StartDate)
                .WhereIf((AdvertisementStatus)input.AdvertisementStatus == AdvertisementStatus.Expired,
                adv => DateTime.Now > adv.EndDate)
                .WhereIf((AdvertisementStatus)input.AdvertisementStatus == AdvertisementStatus.Active,
                adv => DateTime.Now >= adv.StartDate && DateTime.Now <= adv.EndDate)
                .WhereIf(input.IsFilteringByStartDate, adv => adv.StartDate >= input.StartDate)
                .WhereIf(input.IsFilteringByEndDate, adv => adv.EndDate <= input.EndDate)
                .OrderBy(input.Sorting!);

            var advertisements = await AsyncExecuter.ToListAsync(query.PageBy(input));
            var advertisementsDto = new PagedResultDto<AdvertisementDto>
            {
                Items = ObjectMapper.Map<List<Advertisement>, List<AdvertisementDto>>(advertisements),
                TotalCount = await AsyncExecuter.CountAsync(input.IsAnyFilterApplied ? query : queryable)
            };
            if (input != null && !string.IsNullOrWhiteSpace(input.Filter))
            {
                var advertisementsByAdvertiserFilter = new List<AdvertisementDto>();
                var advertiserSearchFilterDto = ObjectMapper.Map<AdvertisementSearchFilterDto, AdvertiserSearchFilterDto>(input);
                advertiserSearchFilterDto.Sorting = "name desc";
                var advertisersDto = await _advertiserAppService.GetListAsync(advertiserSearchFilterDto);
                foreach (var advertiserDto in advertisersDto.Items)
                {
                    var queryableAdvertiser = await _advertisementRepository.GetQueryableAsync();
                    var queryAdvertiser = queryableAdvertiser.Where(e => e.AdvertiserId == advertiserDto.Id)
                        .WhereIf(input.IsFilteringByAdvertiser, adv => adv.AdvertiserId == input.AdvertiserId)
                        .WhereIf(input.IsFilteringByTablet, adv => tabletAdvertisements.Contains(adv))
                        .WhereIf(input.AdvertisementNatureType == (int)AdvertisementNatureType.Demo,
                        adv => adv.IsDemo == true)
                        .WhereIf(input.AdvertisementNatureType == (int)AdvertisementNatureType.Real,
                        adv => adv.IsDemo == false)
                        .WhereIf((AdvertisementStatus)input.AdvertisementStatus == AdvertisementStatus.NotStarted,
                        adv => DateTime.Now < adv.StartDate)
                        .WhereIf((AdvertisementStatus)input.AdvertisementStatus == AdvertisementStatus.Expired,
                        adv => DateTime.Now > adv.EndDate)
                        .WhereIf((AdvertisementStatus)input.AdvertisementStatus == AdvertisementStatus.Active,
                        adv => DateTime.Now >= adv.StartDate && DateTime.Now <= adv.EndDate)
                        .WhereIf(input.IsFilteringByStartDate, adv => adv.StartDate >= input.StartDate)
                        .WhereIf(input.IsFilteringByEndDate, adv => adv.EndDate <= input.EndDate);
                    var advertiserAds = await AsyncExecuter.ToListAsync(queryAdvertiser);
                    foreach (var advertiserAd in advertiserAds)
                    {
                        var isAdded = advertisementsDto.Items.Any(e => e.Id == advertiserAd.Id);
                        if (!isAdded)
                        {
                            var advertisementByAdvertiserFilter = ObjectMapper.Map<Advertisement, AdvertisementDto>(advertiserAd);
                            advertisementsByAdvertiserFilter.Add(advertisementByAdvertiserFilter);
                        }
                    }
                }

                advertisementsDto.Items = advertisementsDto.Items.Concat(advertisementsByAdvertiserFilter.AsEnumerable()).ToList();
                advertisementsDto.TotalCount += advertisementsByAdvertiserFilter.Count;
            }
            advertisementsDto.Items = GeneralUtility.OrderList(advertisementsDto, input!.Sorting!);

            return advertisementsDto;
        }

        [Authorize(CarShareAdPermissions.Advertisements.Delete)]
        public override async Task DeleteAsync(Guid id)
        {
            var advertisement = await base.GetAsync(id);
            await base.DeleteAsync(id);
            var notification = new EntityChangeNotification()
            {
                Id = id,
                EntityType = NotificationEntityType.Advertisement,
                NotificationType = NotificationType.Delete
            };
            string topic = advertisement.IsDemo
                ? _configuration.GetSection("Firebase:DemoTopic").Value!
                : _configuration.GetSection("Firebase:Topic").Value!;
            await _firebaseCMService.SendNotificationByTopic(topic, notification);
        }

        [AllowAnonymous]
        public async Task<DownloadResourceDto> DownloadResource(Guid id, string resourceType)
        {
            using var uow = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true);
            var advertisement = await Repository.GetAsync(id);
            string fileName = string.Empty;
            string identifier = string.Empty;
            bool isVideo = false;
            Stream stream = new MemoryStream();

            switch (resourceType)
            {
                case "_voucher":
                    fileName = advertisement.VoucherFileName!;
                    identifier = advertisement.Id.ToString();
                    break;
                case "_logo":
                    var advertiser = await _advertiserRepository.GetAsync(advertisement.AdvertiserId);
                    fileName = advertiser.LogoFileName!;
                    identifier = advertiser.Id.ToString();
                    break;
                case "_advertisement":
                    fileName = advertisement.FileName;
                    identifier = advertisement.Id.ToString();
                    isVideo = advertisement.AdvertismentType == Enums.AdvertisementType.Video;
                    break;
                default:
                    break;
            }

            var blobName = $"{identifier}{resourceType}{Path.GetExtension(fileName)}";

            try
            {
                if (resourceType == "_voucher" || resourceType == "_advertisement")
                {
                    stream = await _blobAdvertisementContainer.GetAsync(blobName);
                }
                else if (resourceType == "_logo")
                {
                    stream = await _blobAdvertiserContainer.GetAsync(blobName);
                }

                return new DownloadResourceDto
                {
                    File = stream,
                    FileName = fileName,
                    Success = true,
                    IsVideo = isVideo
                };
            }
            catch (Exception ex)
            {
                return new DownloadResourceDto()
                {
                    Success = false
                };
            }
        }

        [AllowAnonymous]
        public async Task<AdvertisementVisibilityFeaturesDto> CheckAdvertisementVisibilityFeatures(Guid id)
        {
            try
            {
                var advertisement = await _advertisementRepository.GetAsync(e => e.Id == id);
                if (advertisement == null)
                {
                    return new AdvertisementVisibilityFeaturesDto();
                }

                return new AdvertisementVisibilityFeaturesDto()
                {
                    IsLeadFormEnabled = advertisement.EnableLeadForm,
                    IsVoucherEnabled = advertisement.EnableVoucher,
                    AdvertisementFileName = advertisement.FileName,
                    VoucherFileName = advertisement.VoucherFileName,
                    IsExternalResourceEnabled = advertisement.EnableExternalResourceURL,
                    ExternalResourceURL = advertisement.ExternalResourceURL
                };
            }
            catch (Exception)
            {
                return new AdvertisementVisibilityFeaturesDto();
            }
        }

        [AllowAnonymous]
        public async Task<List<AdvertisementDto>> GetAllAdvertisementsIncludingDeletedAsync(Guid? advertiserId)
        {
            using (_dataFilter.Disable<ISoftDelete>())
            {
                var ads = await Repository.GetListAsync(e => !advertiserId.HasValue || e.AdvertiserId == advertiserId);
                return await MapToGetListOutputDtosAsync([.. ads.OrderByDescending(e => e.CreationTime)]);
            }
        }

        private void ValidateAdvertisementFileType(AdvertisementType advertisementType, IFormFile advertisementFile)
        {
            string contentType = advertisementFile.ContentType.ToLower();

            if (advertisementType == AdvertisementType.Video && contentType.Contains("image"))
            {
                throw new InvalidAdvertisementVideoMimeTypeException();
            }
            else if (advertisementType != AdvertisementType.Video && contentType.Contains("video"))
            {
                throw new InvalidAdvertisementImageMimeTypeException();
            }
        }

        private void ValidateAdvertisementDates(DateTime startDate, DateTime endDate)
        {
            if (startDate >= endDate)
            {
                throw new AdvertisementEndDateMustBeGreaterThanStartDateException(endDate, startDate);
            }

            //DateTime currentDate = DateTime.Now;
            //if (currentDate >= startDate && currentDate >= endDate)
            //{
            //    throw new InvalidAdvertisementDatesException(endDate, currentDate);
            //}
        }

        private void ValidateVoucherFile(IFormFile voucherFile)
        {
            if (voucherFile != null && voucherFile.Length > 0)
            {
                if (voucherFile.ContentType.ToLower().Contains("video"))
                {
                    throw new InvalidAdvertisementVoucherImageMimeTypeException();
                }
            }
        }

        private bool IsNotificationRequired(AdvertisementDto current, AdvertisementDto updated, out NotificationType notificationType)
        {
            bool required = false;
            notificationType = NotificationType.None;

            switch (current.AdvertisementStatus)
            {
                case AdvertisementStatus.NotStarted:
                    switch (updated.AdvertisementStatus)
                    {
                        case AdvertisementStatus.Active:
                            notificationType = NotificationType.Create;
                            required = true;
                            break;

                        case AdvertisementStatus.NotStarted:
                        case AdvertisementStatus.Expired:
                            break;
                    }
                    break;

                case AdvertisementStatus.Active:
                    switch (updated.AdvertisementStatus)
                    {
                        case AdvertisementStatus.NotStarted:
                        case AdvertisementStatus.Expired:
                            notificationType = NotificationType.Delete;
                            required = true;
                            break;

                        case AdvertisementStatus.Active:
                            notificationType = NotificationType.Update;
                            required = true;
                            break;
                    }
                    break;

                case AdvertisementStatus.Expired:
                    switch (updated.AdvertisementStatus)
                    {
                        case AdvertisementStatus.NotStarted:
                        case AdvertisementStatus.Expired:
                            notificationType = NotificationType.Delete;
                            required = true;
                            break;

                        case AdvertisementStatus.Active:
                            notificationType = NotificationType.Create;
                            required = true;
                            break;
                    }
                    break;
            }

            return required;
        }
    }
}
