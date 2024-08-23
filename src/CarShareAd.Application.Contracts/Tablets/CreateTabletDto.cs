using CarShareAd.Enums;
using System.ComponentModel.DataAnnotations;

namespace CarShareAd.Tablets
{
    public class CreateTabletDto
    {
        [Required]
        [StringLength(100)]
        public string BrandName { get; set; }
        [Required]
        public InstallationPlacement InstallationPlacement { get; set; }
        [Required]
        public int VehicleUniqueNumber { get; set; }
        [Required]
        public string FireBaseRegistrationToken { get; set; }
        [Required]
        public bool IsDemo { get; set; }
    }
}
