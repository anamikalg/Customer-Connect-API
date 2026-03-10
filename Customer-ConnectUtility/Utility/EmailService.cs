using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerUtility.Utility
{
    public static class EmailService
    {
        public static readonly string _senderEmail = Convert.ToString(ConfigurationManager.AppSettings["SenderEmail"]);
        public static readonly string _password = Convert.ToString(ConfigurationManager.AppSettings["Password"]);
        public static readonly string _host = Convert.ToString(ConfigurationManager.AppSettings["Host"]);
        public static readonly string _port = Convert.ToString(ConfigurationManager.AppSettings["Port"]);
        public static readonly string _emailServiceEnable = Convert.ToString(ConfigurationManager.AppSettings["EmailServiceEnable"]);
        public static readonly bool _enableSSL = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableSSL"]);
        

        public static int SendEmail(string email, string subject, string body, List<string> EmailCcList)
        {
            try
            {
                if(_emailServiceEnable.ToUpper() == "TRUE")
                {
                    using (MailMessage mail = new MailMessage())
                    {
                        if (!string.IsNullOrEmpty(email))
                            mail.To.Add(email.Trim());

                        foreach (var ccEmail in EmailCcList ?? new System.Collections.Generic.List<string>())
                        {
                            if (!string.IsNullOrEmpty(ccEmail))
                                mail.CC.Add(ccEmail.Trim());
                        }

                        mail.From = new MailAddress(_senderEmail.Trim());
                        mail.Subject = subject;
                        mail.Body = body;
                        mail.IsBodyHtml = true;
                        mail.BodyEncoding = System.Text.Encoding.UTF8;
                        mail.Priority = MailPriority.High;
                        using (var smtp = new SmtpClient())
                        {
                            smtp.Host = _host;
                            smtp.Port = Convert.ToInt32(_port);
                            smtp.EnableSsl = _enableSSL;    
                            smtp.Credentials = new NetworkCredential(_senderEmail, _password);                            
                            smtp.Send(mail);
                        }                        
                    }
                }               

                return 1;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public static async Task<int> SendEmailAsync(string email, string subject, string body, List<string> EmailCcList)
        {
            try
            {
                if (_emailServiceEnable.ToUpper() == "TRUE")
                {
                    using (MailMessage mail = new MailMessage())
                    {
                        if (!string.IsNullOrEmpty(email))
                            mail.To.Add(email.Trim());

                        foreach (var ccEmail in EmailCcList ?? new List<string>())
                        {
                            if (!string.IsNullOrEmpty(ccEmail))
                                mail.CC.Add(ccEmail.Trim());
                        }

                        mail.From = new MailAddress(_senderEmail.Trim());
                        mail.Subject = subject;
                        mail.Body = body;
                        mail.IsBodyHtml = true;
                        mail.BodyEncoding = System.Text.Encoding.UTF8;
                        mail.Priority = MailPriority.High;

                        using (SmtpClient smtp = new SmtpClient(_host))
                        {
                            smtp.EnableSsl = _enableSSL;
                            smtp.UseDefaultCredentials = false;
                            smtp.Credentials = new NetworkCredential(_senderEmail, _password);
                            smtp.Port = Convert.ToInt32(_port);

                            await smtp.SendMailAsync(mail); // Async
                        }
                    }
                }

                return 1;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }

}
