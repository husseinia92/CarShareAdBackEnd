using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;

namespace CarShareAd.Tablets
{
    public class WrongInstallationPlacementException : BusinessException
    {
        public WrongInstallationPlacementException() : base(CarShareAdDomainErrorCodes.WrongInstallationPlacementValue)
        { }
    }
}
