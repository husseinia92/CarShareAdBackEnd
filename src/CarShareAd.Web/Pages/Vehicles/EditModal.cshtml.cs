using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using CarShareAd.Vehicles;

namespace CarShareAd.Web.Pages.Vehicles
{
    public class EditModalModel : CarShareAdPageModel
    {
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }

        [BindProperty]
        public CreateUpdateVehicleDto Vehicle { get; set; }

        private readonly IVehicleAppService _vehicleAppService;

        public EditModalModel(IVehicleAppService vehicleAppService)
        {
            _vehicleAppService = vehicleAppService;
        }

        public async Task OnGetAsync()
        {
            var vehicleDto = await _vehicleAppService.GetAsync(Id);
            Vehicle = ObjectMapper.Map<VehicleDto, CreateUpdateVehicleDto>(vehicleDto);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _vehicleAppService.UpdateAsync(Id, Vehicle);
            return NoContent();
        }
    }
}
