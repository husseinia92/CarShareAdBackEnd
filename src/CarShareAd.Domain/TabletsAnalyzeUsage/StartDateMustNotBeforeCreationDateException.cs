using System;
using Volo.Abp;

namespace CarShareAd.TabletsAnalyzeUsage
{
    public class StartDateMustNotBeforeCreationDateException : BusinessException
    {
        public StartDateMustNotBeforeCreationDateException(string creationDate,
            string startDate)
        : base(CarShareAdDomainErrorCodes.StartDateMustNotBeforeCreationDate)
        {
            WithData("startDate", startDate);
            WithData("creationDate", creationDate);
        }
    }
}
