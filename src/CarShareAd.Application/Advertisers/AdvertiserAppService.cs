using CarShareAd.Advertisements;
using CarShareAd.Emailing;
using CarShareAd.Permissions;
using CarShareAd.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using PasswordGenerator;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.BlobStoring;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Emailing;
using Volo.Abp.Identity;
using Volo.Abp.TextTemplating;
using IdentityUser = Volo.Abp.Identity.IdentityUser;

namespace CarShareAd.Advertisers
{
    [Authorize(CarShareAdPermissions.Advertisers.Default)]
    public class AdvertiserAppService :
        CrudAppService<
            Advertiser,
            AdvertiserDto,
            Guid,
            AdvertiserSearchFilterDto,
            CreateUpdateAdvertiserDto>,
        IAdvertiserAppService
    {
        private readonly IEmailSender _emailSender;
        private readonly IdentityUserManager _identityUserManager;
        protected IOptions<IdentityOptions> _identityOptions { get; }
        private readonly ITemplateRenderer _templateRenderer;
        private readonly IConfiguration _configuration;
        private readonly IBlobContainer<AdvertiserContainer> _blobContainer;
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;
        private readonly IRepository<Advertisement> _advertisementRepository;
        private readonly IRepository<IdentityUser, Guid> _identityRepository;
        private readonly IRepository<Volo.Abp.Identity.IdentityRole, Guid> _roleRepository;

        public AdvertiserAppService(IRepository<Advertiser, Guid> repository,
                                    IEmailSender emailSender,
                                    IdentityUserManager identityUserManager,
                                    IOptions<IdentityOptions> identityOptions,
                                    ITemplateRenderer templateRenderer,
                                    IConfiguration configuration,
                                    IBlobContainer<AdvertiserContainer> blobContainer,
                                    IStringLocalizer<Localization.CarShareAdResource> stringLocalizer,
                                    IRepository<Advertisement> advertisementRepository,
                                    IRepository<IdentityUser, Guid> identityRepository,
                                    IRepository<Volo.Abp.Identity.IdentityRole, Guid> roleRepository)
            : base(repository)
        {
            GetPolicyName = CarShareAdPermissions.Advertisers.Default;
            GetListPolicyName = CarShareAdPermissions.Advertisers.Default;
            CreatePolicyName = CarShareAdPermissions.Advertisers.Create;
            UpdatePolicyName = CarShareAdPermissions.Advertisers.Edit;
            DeletePolicyName = CarShareAdPermissions.Advertisers.Delete;
            _emailSender = emailSender;
            _identityUserManager = identityUserManager;
            _identityOptions = identityOptions;
            _templateRenderer = templateRenderer;
            _configuration = configuration;
            _blobContainer = blobContainer;
            _stringLocalizer = stringLocalizer;
            _advertisementRepository = advertisementRepository;
            _identityRepository = identityRepository;
            _roleRepository = roleRepository;
        }

        [Authorize(CarShareAdPermissions.Advertisers.Create)]
        public override async Task<AdvertiserDto> CreateAsync(CreateUpdateAdvertiserDto input)
        {
            ValidateInput(input);

            var createDto = await base.CreateAsync(input);

            if (input.Logo != null && input.Logo.Length > 0)
            {
                var blobName = string.Concat(createDto.Id, "_logo", Path.GetExtension(input.Logo.FileName)).ToString();
                using var stream = new MemoryStream();
                input.Logo.CopyTo(stream);
                var bytes = stream.ToArray();
                await _blobContainer.SaveAsync(blobName, bytes, true);
            }

            await _identityOptions.SetAsync();

            var user = new IdentityUser(
                GuidGenerator.Create(),
                input.Email,
                input.Email,
                CurrentTenant.Id
            );

            user.SetProperty("AdvertiserId", createDto.Id);
            var pwd = new Password(6).IncludeLowercase().IncludeUppercase().IncludeSpecial().IncludeNumeric();
            var password = pwd.Next();
            (await _identityUserManager.CreateAsync(user, password)).CheckErrors();
            await UpdateUserByInput(user, new IdentityUserCreateDto()
            {
                Email = input.Email,
                PhoneNumber = input.PhoneNumber,
                IsActive = true,
                Name = input.Name,
                UserName = input.Email,
                Password = password,
                Surname = input.Email,
                LockoutEnabled = true,
                RoleNames = [_configuration["DefaultRole"]]
            });
            (await _identityUserManager.UpdateAsync(user)).CheckErrors();

            await CurrentUnitOfWork.SaveChangesAsync();
            var advertiser = await Repository.GetAsync(createDto.Id);
            if (input.Logo != null && input.Logo.Length > 0)
            {
                advertiser.LogoFileName = input.Logo.FileName;
            }
            var model = new
            {
                title = "Advytech – Your Access Details",
                name = input.Name,
                portal = $"{_configuration["App:SelfUrl"]!}",
                email = input.Email,
                password,
                currentyear = Convert.ToString(DateTime.Now.Year),
                advylogo = $"{_configuration["App:SelfUrl"]}{_configuration.GetSection("DefaultLogoPath").Value!}",
                changepassword = $"{_configuration["App:SelfUrl"]!}/Account/Manage"
            };

            var text = await _templateRenderer.RenderAsync(EmailTemplates.NewAdvertiser, model);
            await _emailSender.SendAsync(user.Email, model.title, text, true,
                new AdditionalEmailSendingArgs()
                {
                    CC = [.. _configuration.GetSection("AdminNotificationEmails").Value!.Split(',')]
                });

            return createDto;
        }

        [Authorize(CarShareAdPermissions.Advertisers.Edit)]
        public override async Task<AdvertiserDto> UpdateAsync(Guid id, CreateUpdateAdvertiserDto input)
        {
            if (await Repository.AnyAsync(e => e.Email == input.Email && e.Id != id))
            {
                throw new AdvertiserEmailAlreadyUsedException();
            }

            if (input.Logo != null && input.Logo.Length > 0)
            {
                var blobName = string.Concat(id, "_logo", Path.GetExtension(input.Logo.FileName)).ToString();
                using var stream = new MemoryStream();
                input.Logo.CopyTo(stream);
                var bytes = stream.ToArray();
                await _blobContainer.SaveAsync(blobName, bytes, true);
                var advertiser = await Repository.GetAsync(id);
                advertiser.LogoFileName = input.Logo.FileName;
            }

            return await base.UpdateAsync(id, input);
        }

        [Authorize(CarShareAdPermissions.Advertisers.Default)]
        public override async Task<PagedResultDto<AdvertiserDto>> GetListAsync(AdvertiserSearchFilterDto input)
        {
            var queryable = await base.Repository.GetQueryableAsync();
            var query = queryable
            .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
            e => e.CommercialNumber.ToLower().Contains(input.Filter.Trim().ToLower())
            || e.Email.ToLower().Contains(input.Filter.Trim().ToLower())
            || e.Name.ToLower().Contains(input.Filter.Trim().ToLower())
            || e.PhoneNumber.ToLower().Contains(input.Filter.Trim().ToLower()))
            .OrderBy(input.Sorting!)
            .PageBy(input);

            var count = await AsyncExecuter.CountAsync(string.IsNullOrWhiteSpace(input.Filter) ? queryable : query);
            var advertisers = await AsyncExecuter.ToListAsync(query);
            var result = ObjectMapper.Map<List<Advertiser>, List<AdvertiserDto>>(advertisers);
            var advertisersDto = new PagedResultDto<AdvertiserDto> { Items = result, TotalCount = count };
            List<AdvertiserDto> orderedAdvertisers = [];
            orderedAdvertisers = GeneralUtility.OrderList(advertisersDto, input.Sorting!);
            advertisersDto.Items = orderedAdvertisers;

            return advertisersDto;
        }

        protected virtual async Task UpdateUserByInput(IdentityUser user, IdentityUserCreateOrUpdateDtoBase input)
        {
            if (!string.Equals(user.Email, input.Email, StringComparison.InvariantCultureIgnoreCase))
            {
                (await _identityUserManager.SetEmailAsync(user, input.Email)).CheckErrors();
            }

            if (!string.Equals(user.PhoneNumber, input.PhoneNumber, StringComparison.InvariantCultureIgnoreCase))
            {
                (await _identityUserManager.SetPhoneNumberAsync(user, input.PhoneNumber)).CheckErrors();
            }

        (await _identityUserManager.SetLockoutEnabledAsync(user, input.LockoutEnabled)).CheckErrors();

            user.Name = input.Name;
            user.Surname = input.Surname;
            (await _identityUserManager.UpdateAsync(user)).CheckErrors();
            user.SetIsActive(input.IsActive);
            if (input.RoleNames != null)
            {
                (await _identityUserManager.SetRolesAsync(user, input.RoleNames)).CheckErrors();
            }
        }

        public async Task<List<AdvertiserDto>> GetAllActiveAsync()
        {
            var queryable = await Repository.GetQueryableAsync();
            var activeAdvertisers = queryable.Where(s => !s.IsDeleted).OrderByDescending(e => e.CreationTime).ToList();
            var activeAdvertisersDto = ObjectMapper.Map<List<Advertiser>, List<AdvertiserDto>>(activeAdvertisers);
            return activeAdvertisersDto;
        }

        [AllowAnonymous]
        public async Task<string> GetAdvertiserNameByAdvertisementId(Guid id)
        {
            var advertisement = await _advertisementRepository.FirstOrDefaultAsync(e => e.Id == id);
            if (advertisement == null) return "";

            var advertiser = await Repository
                .FirstOrDefaultAsync(e => e.Id == advertisement.AdvertiserId);
            if (advertiser == null) return "";

            return advertiser.Name;
        }

        [Authorize(CarShareAdPermissions.Advertisers.Delete)]
        public override async Task DeleteAsync(Guid id)
        {
            var hasAd = await _advertisementRepository.AnyAsync(e => e.AdvertiserId == id && !e.IsDeleted);
            if (hasAd)
            {
                throw new AdvertiserHasActiveAdvertisementException();
            }
            await base.DeleteAsync(id);
        }

        public AdvertiserDto? GetAdvertisorByUserId(Guid id)
        {
            var advertiser = Repository
                .GetListAsync(e => e.Id == id)
                .Result?
                .FirstOrDefault();

            if (advertiser != null)
            {
                var advertiserDto = ObjectMapper.Map<Advertiser, AdvertiserDto>(advertiser);
                return advertiserDto;
            }
            else
                return null;
        }

        private void ValidateInput(CreateUpdateAdvertiserDto input)
        {
            if (input.Logo != null && input.Logo.Length > 0)
            {
                if (input.Logo.ContentType.ToLower().Contains("video"))
                {
                    throw new InvalidAdvertiserLogoImageMimeTypeException();
                }
            }

            if (!Regex.IsMatch(input.PhoneNumber, @"^\d+$"))
            {
                throw new InvalidAdvertiserPhoneNumberFormatException();
            }
        }

        public async Task<List<AdvertiserUserDto>> GetAdvertiserUsersByIdAsync(Guid id)
        {
            var advertiser = await GetAsync(id);
            var users = (await _identityRepository.GetListAsync())
            .AsEnumerable()
            .Where(e => e.ExtraProperties.ContainsKey("AdvertiserId") &&
                 Guid.TryParse(e.ExtraProperties["AdvertiserId"]?.ToString(), out var advId) &&
                 advId == advertiser.Id &&
                 !e.IsDeleted)
            .ToList();

            return users.Select(user => new AdvertiserUserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                CreationTime = user.CreationTime,
                Active = user.IsActive
            }).ToList();
        }

        public async Task<bool> LinkUserWithAdvertiser(Guid userId, Guid advertiserId)
        {
            var user = await _identityRepository.FirstOrDefaultAsync(e => e.Id == userId);
            if (user == null || user.IsDeleted) throw new ChooseUserException();

            user.SetProperty("AdvertiserId", advertiserId);
            (await _identityUserManager.UpdateAsync(user)).CheckErrors();

            return true;
        }

        public async Task<List<AdvertiserUserDto>> GetUsersAsync()
        {
            var roles = await _roleRepository.GetListAsync(includeDetails: true);

            var adminRoleId = roles.FirstOrDefault(e => e.Name == "admin")?.Id;

            var users = (await _identityRepository.GetListAsync(true))
                .AsEnumerable()
                .Where(e =>
                    !e.IsDeleted &&
                    !e.ExtraProperties.ContainsKey("AdvertiserId") &&
                    (adminRoleId == null || !e.Roles.Any(r => r.RoleId == adminRoleId)))
                .ToList();

            return users.Select(user => new AdvertiserUserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                CreationTime = user.CreationTime
            }).ToList();
        }
    }
}
