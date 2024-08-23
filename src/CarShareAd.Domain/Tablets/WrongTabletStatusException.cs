using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;

namespace CarShareAd.Tablets
{
    public class WrongTabletStatusException : BusinessException
    {
        public WrongTabletStatusException()
        : base(CarShareAdDomainErrorCodes.WrongTabletStatusForNewVehicle)
        {  }
    }
}
