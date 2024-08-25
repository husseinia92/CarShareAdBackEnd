using Volo.Abp;

namespace CarShareAd.TabletsAnalyzeUsage
{
    public class StartDateRequiredException : BusinessException
    {
        public StartDateRequiredException()
        : base(CarShareAdDomainErrorCodes.StartDateRequired)
        { }
    }
}
