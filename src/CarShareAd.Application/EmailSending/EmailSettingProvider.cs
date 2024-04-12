using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Settings;

namespace CarShareAd.EmailSending
{
    public class EmailSettingProvider(IConfiguration configuration) : SettingDefinitionProvider
    {
        private readonly IConfiguration _configuration = configuration;

        public override void Define(ISettingDefinitionContext context)
        {
            context.Add(
                new SettingDefinition("Smtp.Host", _configuration["Smtp:Host"]),
                new SettingDefinition("Smtp.Port", _configuration["Smtp:Port"]),
                new SettingDefinition("Smtp.UserName", _configuration["Smtp:UserName"]),
                new SettingDefinition("Smtp.Password", _configuration["Smtp:Password"]),
                new SettingDefinition("Smtp.EnableSsl", _configuration["Smtp:EnableSsl"])
                );
        }
    }
}
