using Volo.Abp.Settings;

namespace CarShareAd.Web
{
    public class EmailSettingProvider : SettingDefinitionProvider
    {
        public override void Define(ISettingDefinitionContext context)
        {
            context.Add(
                new SettingDefinition("Smtp.Host", "smtp.elasticemail.com"),
                new SettingDefinition("Smtp.Port", "2525"),
                new SettingDefinition("Smtp.UserName", "carsharead@gmail.com"),
                new SettingDefinition("Smtp.Password", "15A2DD72660C3A76BA94B4D0D39F7C0866C0"),
                new SettingDefinition("Smtp.EnableSsl", "false")
            );
        }
    }
}
