using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.Emailing;
using Volo.Abp.Emailing.Smtp;

namespace CarShareAd.EmailSending
{
    public class ElasticEmailSender /*: EmailSenderBase*/
    {
        //public ElasticEmailSender(IEmailSenderConfiguration configuration, IBackgroundJobManager backgroundJobManager)
        // : base(configuration, backgroundJobManager)
        //{
        //}

        public /*override*/ static async Task<bool> SendEmailAsync(MailMessage mail)
        {
            //mail.Subject = "عيد فطر سعيد";
            //mail.Body = "<!DOCTYPE html>\r\n<html lang=\"en\">\r\n<head>\r\n<meta charset=\"UTF-8\">\r\n<meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">\r\n<title>Eid Mubarak</title>\r\n<style>\r\n  body {\r\n    font-family: Arial, sans-serif;\r\n    background-color: #f5f5f5;\r\n    margin: 0;\r\n    padding: 0;\r\n    display: flex;\r\n    justify-content: center;\r\n    align-items: center;\r\n    height: 100vh;\r\n  }\r\n\r\n  .card {\r\n    background-color: #fff;\r\n    padding: 20px;\r\n    border-radius: 10px;\r\n    box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);\r\n    text-align: center;\r\n  }\r\n\r\n  h1 {\r\n    color: #333;\r\n  }\r\n\r\n  p {\r\n    color: #666;\r\n  }\r\n\r\n  img {\r\n    width: 200px;\r\n    margin-top: 20px;\r\n  }\r\n  \r\n .curved-image-wrapper {\r\n    display: inline-block;\r\n    border-radius: 20px; /* Adjust the value to change the curvature */\r\n    overflow: hidden; /* Clip the image to fit the curved edges */\r\n  }\r\n\r\n  .curved-image {\r\n    width: 200px; /* Adjust the width of the image */\r\n    height: 200px; /* Adjust the height of the image */\r\n    background-image: url('https://res.cloudinary.com/dspb4cxdi/image/upload/v1712788151/200365770-muslim-eid-mubarak-shiny-background-with-lantern-and-moon-vector_tuzdzq.jpg'); /* Replace URL with your image */\r\n    background-size: cover;\r\n    background-position: center;\r\n  }\r\n</style>\r\n</head>\r\n<body>\r\n<div class=\"card\">\r\n  <h1>عيد مبارك</h1>\r\n  <p>كارشير اّد تتمنى لكم عيد فطر سعيد وكل عام وأنتم بخير</p>\r\n  <div class=\"curved-image-wrapper\">\r\n    <div class=\"curved-image\"></div>\r\n  </div>\r\n</body>\r\n</html>\r\n";
            //mail.BodyEncoding = Encoding.UTF8;
            //SmtpClient smtpClient = new("smtp.elasticemail.com", 587)
            //{
            //    Credentials = new NetworkCredential("carsharead@gmail.com", "988F2C3D633B19C8FA4582FE83D13F0091E6"),
            //    EnableSsl = false
            //};
            try
            {
                SmtpClient smtpClient = new("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential("CarShareAd@gmail.com", "nifd hwkv fpyq dzvc"),
                    EnableSsl = true
                };
                await smtpClient.SendMailAsync(mail);
                return true;
            }
            catch (Exception ex)
            {
               return false;
            }  
        }
    }
}
