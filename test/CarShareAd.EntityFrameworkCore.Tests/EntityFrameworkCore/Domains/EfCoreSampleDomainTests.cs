using CarShareAd.Samples;
using Xunit;

namespace CarShareAd.EntityFrameworkCore.Domains;

[Collection(CarShareAdTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<CarShareAdEntityFrameworkCoreTestModule>
{

}
