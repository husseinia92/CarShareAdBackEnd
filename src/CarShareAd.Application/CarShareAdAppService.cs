using System;
using System.Collections.Generic;
using System.Text;
using CarShareAd.Localization;
using Volo.Abp.Application.Services;

namespace CarShareAd;

/* Inherit your application services from this class.
 */
public abstract class CarShareAdAppService : ApplicationService
{
    protected CarShareAdAppService()
    {
        LocalizationResource = typeof(CarShareAdResource);
    }
}
