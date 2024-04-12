using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.Emailing;
using Volo.Abp.Settings;

namespace CarShareAd.EmailSending
{
    public class GmailEmailSender(IEmailSenderConfiguration configuration,
        IBackgroundJobManager backgroundJobManager, ISettingProvider settingProvider) : EmailSenderBase(configuration, backgroundJobManager), IEmailSender
    {
        private readonly ISettingProvider _settingProvider = settingProvider;
        protected override async Task SendEmailAsync(MailMessage mail)
        {
            await NormalizeMailAsync(mail);

            SmtpClient smtpClient = new(await _settingProvider.GetOrNullAsync("Smtp.Host"),
                               Convert.ToInt16(await _settingProvider.GetOrNullAsync("Smtp.Port")))
            {
                Credentials = new NetworkCredential(await _settingProvider.GetOrNullAsync("Smtp.UserName"),
                                   await _settingProvider.GetOrNullAsync("Smtp.Password")),
                EnableSsl = Convert.ToBoolean(await _settingProvider.GetOrNullAsync("Smtp.EnableSsl"))
            };
            await smtpClient.SendMailAsync(mail);
        }
    }
}
