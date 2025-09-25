using DLayer.MailModels;
using Microsoft.Extensions.Options;
using Model.ApiModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace HELPER
{
    public interface ISMS
    {
        public string SendSMS(string MobileNum, string Message);
    }
    public class SMS:ISMS
    {

        private readonly MailSettings _mailSettings;

        public SMS(IOptions<MailSettings> mailSettings)
        {
            _mailSettings = mailSettings.Value;



        }

        public  string SendSMS(string MobileNum, string Message)
        {
            try
            {
                //string smsURL = "" + _mailSettings.SMSAPI + "&sender_id=631&send_type=1&sms_content=" + Message + "&numbers=" + MobileNum;

                //System.Net.WebClient webClient = new System.Net.WebClient();
                //string result = webClient.DownloadString(smsURL);

                return "";
            }
            catch (Exception ex)
            {

                return "";
            }
        

            // return "";
        }
    }
}
