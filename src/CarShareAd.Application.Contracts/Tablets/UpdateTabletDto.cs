using CarShareAd.Enums;
using System.ComponentModel.DataAnnotations;

namespace CarShareAd.Tablets
{
    public class UpdateTabletDto
    {
        [Required]
        [StringLength(100)]
        public string BrandName { get; set; }
        [Required]
        public InstallationPlacement InstallationPlacement { get; set; }
        [Required]
        public TabletStatus Status { get; set; }
        [Required]
        public int VehicleUniqueNumber { get; set; }
        public string FireBaseRegistrationToken { get; set; } = string.Empty;
        [Required]
        public bool EnableUnlockMode { get; set; }
    }
}
