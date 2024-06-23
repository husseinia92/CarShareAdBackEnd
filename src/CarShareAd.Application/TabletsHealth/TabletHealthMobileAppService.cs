using CarShareAd.Emailing;
using CarShareAd.Enums;
using CarShareAd.Tablets;
using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Emailing;
using Volo.Abp.TextTemplating;

namespace CarShareAd.TabletsHealth
{
    [Authorize]
    [RemoteService(IsEnabled = false)]
    public class TabletHealthMobileAppService : CarShareAdAppService, ITabletHealthMobileAppService
    {
        protected readonly IRepository<TabletHealth, Guid> _repository;
        private readonly IEmailSender _emailSender;
        private readonly ITemplateRenderer _templateRenderer;
        private readonly IRepository<Vehicle, Guid> _vehicleRepository;
        private readonly IRepository<Tablet, Guid> _tabletRepository;
        private readonly IConfiguration _configuration;
        public TabletHealthMobileAppService(IRepository<TabletHealth, Guid> repository,
                                      IEmailSender emailSender,
                                      ITemplateRenderer templateRenderer,
                                      IRepository<Vehicle, Guid> vehicleRepository,
                                      IRepository<Tablet, Guid> tabletRepository,
                                      IConfiguration configuration)
        {
            _repository = repository;
            _emailSender = emailSender;
            _templateRenderer = templateRenderer;
            _vehicleRepository = vehicleRepository;
            _tabletRepository = tabletRepository;
            _configuration = configuration;
        }

        public async Task CreateAsync(TabletsHealthCreateDto input)
        {
            var tablet = await _tabletRepository
                .FirstOrDefaultAsync(e => e.Id == input.TabletId && !e.IsDeleted && e.Status == TabletStatus.Active)
                ?? throw new InvalidTabletIdException();

            if (!Enum.IsDefined(typeof(HealthType), input.Type))
            {
                throw new WrongTabletHealthValueException();
            }

            var tabletHealth = await _repository
                .FirstOrDefaultAsync(x => x.TabletId == input.TabletId
                && x.Type == input.Type);

            if (tabletHealth == null)
            {
                await _repository.InsertAsync(ObjectMapper.Map<TabletsHealthCreateDto, TabletHealth>(input));
            }
            else
            {
                if (tabletHealth.Value == input.Value)
                {
                    // IF they have the same values, LastModificationTime will not be modified by default
                    tabletHealth.LastModificationTime = DateTime.Now;
                }
                else
                {
                    tabletHealth.Value = input.Value;
                }

                await _repository.UpdateAsync(tabletHealth);
            }

            int threshold = input.Type == HealthType.Charging
                ? int.Parse(_configuration["TabletsHealth:ChargingThreshold"]!)
                : int.Parse(_configuration["TabletsHealth:BrightnessThreshold"]!);

            if (decimal.TryParse(input.Value, out decimal healthValue))
            {
                if (healthValue < threshold)
                {
                    var vehicle = await _vehicleRepository.GetAsync(tablet.VehicleId);
                    var model = new
                    {
                        uniquenumber = tablet.UniqueNumber,
                        brand = tablet.BrandName,
                        drivername = vehicle.DriverName,
                        driverphonenumber = vehicle.DriverPhoneNumber,
                        type = input.Type,
                        value = input.Value
                    };
                    var text = await _templateRenderer.RenderAsync(EmailTemplates.TabletHealthIssue, model);
                    List<string> adminEmails = [.. _configuration.GetSection("AdminNotificationEmails").Value!.Split(',')];
                    foreach (var adminEmail in adminEmails)
                    {
                        await _emailSender.SendAsync(adminEmail, "Warning - Tablet Health Issue", text);
                    }
                }
            }
        }
    }
}
