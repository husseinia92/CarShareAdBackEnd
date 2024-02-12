using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace CarShareAd.Web.Pages.Vehicles
{
    public class CreateModalModel : CarShareAdPageModel
    {
        [BindProperty]
        public CreateUpdateVehicleDto Vehicle { get; set; }

        private readonly IVehicleAppService _vehicleAppService;

        public CreateModalModel(IVehicleAppService vehicleAppService)
        {
            _vehicleAppService = vehicleAppService;
        }

        public void OnGet()
        {
            Vehicle = new CreateUpdateVehicleDto();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _vehicleAppService.CreateAsync(Vehicle);
            return NoContent();
        }
    }
}
