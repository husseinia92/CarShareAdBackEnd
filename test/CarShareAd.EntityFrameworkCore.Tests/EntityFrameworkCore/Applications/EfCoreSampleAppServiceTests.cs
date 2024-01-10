using CarShareAd.Samples;
using Xunit;

namespace CarShareAd.EntityFrameworkCore.Applications;

[Collection(CarShareAdTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<CarShareAdEntityFrameworkCoreTestModule>
{

}
