using CarShareAd.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CarShareAd.Tablets
{
    public class CreateUpdateTabletDto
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
    }
}
