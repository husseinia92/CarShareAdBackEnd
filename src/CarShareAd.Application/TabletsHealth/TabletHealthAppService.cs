using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarShareAd.Advertisements;
using CarShareAd.Emailing;
using CarShareAd.Tablets;
using CarShareAd.Vehicles;
using PasswordGenerator;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Emailing;
using Volo.Abp.TextTemplating;
using static Volo.Abp.Identity.Settings.IdentitySettingNames;

namespace CarShareAd.TabletsHealth
{
    public class TabletHealthAppService : CarShareAdAppService, ITabletHealthAppService
    {
        protected readonly IRepository<TabletHealth, Guid> _repository;
        private readonly IEmailSender _emailSender;
        private readonly ITemplateRenderer _templateRenderer;
        private readonly IRepository<Vehicle, Guid> _vehicleRepository;
        private readonly IRepository<Tablet, Guid> _tabletRepository;
        public TabletHealthAppService(IRepository<TabletHealth, Guid> repository,
                                      IEmailSender emailSender,
                                      ITemplateRenderer templateRenderer,
                                      IRepository<Vehicle, Guid> vehicleRepository,
                                      IRepository<Tablet, Guid> tabletRepository)
        {
            _repository = repository;
            _emailSender = emailSender;
            _templateRenderer = templateRenderer;
            _vehicleRepository = vehicleRepository;
            _tabletRepository = tabletRepository;
        }

        public async Task Create(TabletsHealthCreateDto input)
        {
            var tabletHealth = await _repository.FirstOrDefaultAsync(x => x.TabletId == input.TabletId && x.Type == input.Type);
            if (tabletHealth == null)
            {
               await _repository.InsertAsync(ObjectMapper.Map<TabletsHealthCreateDto, TabletHealth>(input));
            }
            else
            {
                tabletHealth.Value = input.Value;
                await _repository.UpdateAsync(tabletHealth);
            }
            if (int.Parse(input.Value) < 30)
            {
               var tablet =await _tabletRepository.GetAsync(input.TabletId);
                var vehicle = await _vehicleRepository.GetAsync(tablet.VehicleId);
                var model = new
                {
                    TabletNumber = tablet.UniqueNumber,
                    BrandName = tablet.BrandName,
                    DriverName = vehicle.DriverName,
                    DriverPhoneNumber = vehicle.DriverPhoneNumber,
                };
                var text = await _templateRenderer.RenderAsync(EmailTemplates.TabletHealthIssue, model);
                await _emailSender.SendAsync(
                "",
                    "Welcome To CarSharAdd", text
                );
            }
            
        }
    }
}
