using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLayer.MailModels
{
    public interface IMailService
    {
        Task SendEmailAsync(MailRequest mailRequest); 
          Task<string> SendWelcomeEmailAsync(WelcomeRequest request);
          Task<string> SendActivateEmailAsync(WelcomeRequest request);
          Task<string> Notifacation(string to , string Content,string subject);
    }
}
