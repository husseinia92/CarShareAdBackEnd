using System;
using Volo.Abp;

namespace CarShareAd.TabletsAnalyzeUsage
{
    public class EndDateMustNotGreaterThanCurrentDateException : BusinessException
    {
        public EndDateMustNotGreaterThanCurrentDateException(string currentDate,
            string endDate)
        : base(CarShareAdDomainErrorCodes.EndDateMustNotGreaterThanCurrentDate)
        {
            WithData("endDate", endDate);
            WithData("currentDate", currentDate);
        }
    }
}
