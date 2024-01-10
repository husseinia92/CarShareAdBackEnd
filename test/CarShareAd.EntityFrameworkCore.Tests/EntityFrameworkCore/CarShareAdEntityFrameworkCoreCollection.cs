using Xunit;

namespace CarShareAd.EntityFrameworkCore;

[CollectionDefinition(CarShareAdTestConsts.CollectionDefinitionName)]
public class CarShareAdEntityFrameworkCoreCollection : ICollectionFixture<CarShareAdEntityFrameworkCoreFixture>
{

}
