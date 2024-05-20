using System;
using System.Threading.Tasks;
using CarShareAd.Emailing;
using CarShareAd.Tablets;
using CarShareAd.Vehicles;
using Microsoft.Extensions.Configuration;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Emailing;
using Volo.Abp.TextTemplating;

namespace CarShareAd.TabletsHealth
{
    public class TabletHealthAppService : CarShareAdAppService, ITabletHealthAppService
    {
        protected readonly IRepository<TabletHealth, Guid> _repository;
        private readonly IEmailSender _emailSender;
        private readonly ITemplateRenderer _templateRenderer;
        private readonly IRepository<Vehicle, Guid> _vehicleRepository;
        private readonly IRepository<Tablet, Guid> _tabletRepository;
        private readonly IConfiguration _configuration;
        public TabletHealthAppService(IRepository<TabletHealth, Guid> repository,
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

        public async Task Create(TabletsHealthCreateDto input)
        {
            var tabletHealth = await _repository
                .FirstOrDefaultAsync(x => x.TabletId == input.TabletId 
                && x.Type == input.Type);

            if (tabletHealth == null)
            {
               await _repository.InsertAsync(ObjectMapper.Map<TabletsHealthCreateDto, TabletHealth>(input));
            }
            else
            {
                tabletHealth.Value = input.Value;
                await _repository.UpdateAsync(tabletHealth);
            }

            int threshold = input.Type == Enums.HealthType.Charge 
                ? int.Parse(_configuration["TabletsHealth:ChargeThreshold"]!) 
                : int.Parse(_configuration["TabletsHealth:BrightnessThreshold"]!);

            if (int.Parse(input.Value) < threshold)
            {
                var tablet = await _tabletRepository.GetAsync(input.TabletId);
                var vehicle = await _vehicleRepository.GetAsync(tablet.VehicleId);
                var model = new
                {
                    uniquenumber = tablet.UniqueNumber,
                    brand =  tablet.BrandName,
                    drivername = vehicle.DriverName,
                    driverphonenumber = vehicle.DriverPhoneNumber,
                    type = input.Type,
                    value = input.Value
                };
                var text = await _templateRenderer.RenderAsync(EmailTemplates.TabletHealthIssue, model);
                await _emailSender.SendAsync(_configuration["TabletsHealth:NotifiedEmail"]!,
                    "Warning - Tablet Health Issue", text);
            }   
        }
    }
}
