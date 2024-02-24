using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using CarShareAd.Vehicles;
using System.ComponentModel.DataAnnotations;
using CarShareAd.Enums;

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

        public class CreateUpdateVehicleDtoViewModel
        {
            [Required]
            [StringLength(100)]
            public string DriverName { get; set; }
            [Required]
            [StringLength(50)]
            public string DriverPhoneNumber { get; set; }
            [Required]
            public string AvgDailyWorkingHours { get; set; }
            [StringLength(500)]
            public string DriverAddress { get; set; }
            [Required]
            [DataType(DataType.Date)]
            public DateTime WorkingStartDate { get; set; }
            [Required]
            [StringLength(100)]
            public string DriverAppName { get; set; }
            [Required]
            public string DriverAppRating { get; set; }
            [Required]
            [StringLength(50)]
            public string PlateNumber { get; set; }
            [Required]
            [StringLength(100)]
            public string DriverAppUserName { get; set; }
            public DriverStatus Status { get; set; }
        }

    }
}
