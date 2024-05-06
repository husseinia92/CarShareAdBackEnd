using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CarShareAd.Web.Pages.Vehicles
{
    public class ShowVehicleInfoModalModel(IVehicleAppService vehicleAppService) : CarShareAdPageModel
    {
        private readonly IVehicleAppService _vehicleAppService = vehicleAppService;

        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }
        public string Make {  get; set; }
        public string Model {  get; set; }
        public string Year { get; set; }
        public string ErrorMsg { get; set; }
        public async Task OnGetAsync()
        {
            var vehicleInfo = await _vehicleAppService.GetAsync(Id);
            if (vehicleInfo != null)
            {
                Make = vehicleInfo.Make;
                Model = vehicleInfo.Model;
                Year = Convert.ToString(vehicleInfo.Year);
                Year = Year == "0" ? "" : Year;
            }
            else
            {
                ErrorMsg = "VehicleInformationIsNotAvailable";
            }
        }
    }
}
