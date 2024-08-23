using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;

namespace CarShareAd.Tablets
{
    public class WrongInstallationPlacementValueException : BusinessException
    {
        public WrongInstallationPlacementValueException() : base(CarShareAdDomainErrorCodes.WrongInstallationPlacementValue)
        { }
    }
}
