using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using CarShareAd.Tablets;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using CarShareAd.Vehicles;
using System.Threading;
using System.ComponentModel.DataAnnotations;
using CarShareAd.Enums;
using Volo.Abp.AspNetCore.Mvc.UI.Bootstrap.TagHelpers.Form;
using Microsoft.Extensions.Localization;

namespace CarShareAd.Web.Pages.Tablets
{
    public class EditModalModel : CarShareAdPageModel
    {
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }

        [BindProperty]
        public UpdateTabletDtoViewModel Tablet { get; set; }

        public List<SelectListItem> VehicleDropdownItems { get; set; } = [];

        private readonly ITabletAppService _tabletAppService;
        private readonly IVehicleAppService _vehicleAppService;
        private readonly IStringLocalizer<EditModalModel> _localizer;

        public EditModalModel(ITabletAppService tabletAppService,
            IVehicleAppService vehicleAppService, IStringLocalizer<EditModalModel> localizer)
        {
            _tabletAppService = tabletAppService;
            _vehicleAppService = vehicleAppService;
            _localizer = localizer;
        }

        public async Task OnGetAsync()
        {
            var tabletDto = await _tabletAppService.GetAsync(Id);
            Tablet = ObjectMapper.Map<TabletDto, UpdateTabletDtoViewModel>(tabletDto);
            var vehicles = await _vehicleAppService.GetAllVehiclesAsync();
            var cts = new CancellationTokenSource();
            ParallelOptions parallelOptions = new()
            {
                MaxDegreeOfParallelism = 1,
                CancellationToken = cts.Token
            };

            await Parallel.ForEachAsync(vehicles, parallelOptions, async (vehicle, ct) =>
            {
                var vehicleItem = new SelectListItem()
                {
                    Value = Convert.ToString(vehicle.UniqueNumber),
                    Text = $"{vehicle.DriverName} - {vehicle.DriverPhoneNumber} - {vehicle.UniqueNumber}",
                    Selected = vehicle.UniqueNumber == tabletDto.VehicleUniqueNumber
                };
                VehicleDropdownItems.Add(vehicleItem);
            });
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var tablet = ObjectMapper.Map<UpdateTabletDtoViewModel, UpdateTabletDto>(Tablet);
            await _tabletAppService.UpdateAsync(Id, tablet);
            return NoContent();
        }

        public class UpdateTabletDtoViewModel
        {
            [Required]
            [SelectItems(nameof(VehicleDropdownItems))]
            public int Vehicle { get; set; }
            [Required]
            [StringLength(100)]
            public string BrandName { get; set; }
            [Required]
            public InstallationPlacement InstallationPlacement { get; set; }
            [Required]
            public TabletStatus Status { get; set; }
        }
    }
}
