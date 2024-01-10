using Volo.Abp.Settings;

namespace CarShareAd.Settings;

public class CarShareAdSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(CarShareAdSettings.MySetting1));
    }
}
