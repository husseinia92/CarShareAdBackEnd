using CarShareAd.Advertisements;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace CarShareAd.Voucher
{
    public class VoucherDownload : FullAuditedAggregateRoot<Guid>
    {
        public DateTime Date { get; set; }
        public Guid AdvertisementId { get; set; }
        [ForeignKey("AdvertisementId")]
        public Advertisement Advertisement { get; set; }
        public string Longitude { get; set; }
        public string Latitude { get; set; }
    }
}
