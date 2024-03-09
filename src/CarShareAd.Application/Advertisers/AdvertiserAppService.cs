using CarShareAd.Emailing;
using CarShareAd.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PasswordGenerator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Emailing;
using Volo.Abp.Identity;
using Volo.Abp.ObjectExtending;
using Volo.Abp.TextTemplating;

namespace CarShareAd.Advertisers
{
    [Authorize(CarShareAdPermissions.Advertisers.Default)]
    public class AdvertiserAppService :
        CrudAppService<
            Advertiser, //The Book entity
            AdvertiserDto, //Used to show books
            Guid, //Primary key of the book entity
            PagedAndSortedResultRequestDto, //Used for paging/sorting
            CreateUpdateAdvertiserDto>, //Used to create/update a book
        IAdvertiserAppService //implement the IBookAppService

    {
        private readonly IEmailSender _emailSender;
        private readonly IdentityUserManager _identityUserManager;
        protected IOptions<IdentityOptions> IdentityOptions { get; }
        private readonly ITemplateRenderer _templateRenderer;
        private readonly IConfiguration _configuration;
        public AdvertiserAppService(IRepository<Advertiser, Guid> repository,
                                    IEmailSender emailSender,
                                    IdentityUserManager identityUserManager,
                                    IOptions<IdentityOptions> identityOptions,
                                    ITemplateRenderer templateRenderer,
                                    IConfiguration configuration) : base(repository)
        {
            GetPolicyName = CarShareAdPermissions.Advertisers.Default;
            GetListPolicyName = CarShareAdPermissions.Advertisers.Default;
            CreatePolicyName = CarShareAdPermissions.Advertisers.Create;
            UpdatePolicyName = CarShareAdPermissions.Advertisers.Edit;
            DeletePolicyName = CarShareAdPermissions.Advertisers.Delete;
            _emailSender = emailSender;
            _identityUserManager = identityUserManager;
            IdentityOptions = identityOptions;
            _templateRenderer = templateRenderer;
            _configuration = configuration;
        }
        public override async Task<AdvertiserDto> CreateAsync(CreateUpdateAdvertiserDto input)
        {
            var createDto = await base.CreateAsync(input);
            await IdentityOptions.SetAsync();

            var user = new IdentityUser(
                GuidGenerator.Create(),
                input.Email,
                input.Email,
                CurrentTenant.Id
            );
            
            user.SetProperty("AdvertiserId", createDto.Id);
            var pwd = new Password(12).IncludeLowercase().IncludeUppercase().IncludeSpecial().IncludeNumeric();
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
                LockoutEnabled= true,
                RoleNames = [_configuration["DefaultRole"]]
            });
            (await _identityUserManager.UpdateAsync(user)).CheckErrors();

            await CurrentUnitOfWork.SaveChangesAsync();
            var advertiser = await Repository.GetAsync(createDto.Id);

            var model = new
            {
                Name = input.Name,
                UserName = input.Email,
                Password = password,
            };
            var text = await _templateRenderer.RenderAsync(EmailTemplates.NewAdvertiser, model);
            await _emailSender.SendAsync(
            user.Email,
                "Welcome To CarSharAdd", text
            );
            return createDto;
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
            var activeAdvertisers =  queryable.Where(s => !s.IsDeleted).ToList();
            var activeAdvertisersDto = ObjectMapper.Map<List<Advertiser>, List<AdvertiserDto>>(activeAdvertisers);
            return activeAdvertisersDto;
        }
    }
}
