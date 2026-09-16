using Application.Emails;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Implementation.Emails
{
  public class SmtpEmailSender : IEmailSender
  {
    private string _email;
    private string _appPassword;

    public SmtpEmailSender(string email, string appPasword)
    {
        _email = email;
        _appPassword = appPasword;
    }
    public void SendEmail(string recipient, string subject, string htmlContent)
    {
        using var message = new MailMessage
        {
          From = new MailAddress(_email, "Veljko Veljkovic 107/22"),
          Subject = subject,
          Body = htmlContent,
          IsBodyHtml = true
        };

        message.To.Add(recipient);

        using SmtpClient client = new SmtpClient("smtp.gmail.com", 587)
        {
          EnableSsl = true,
          DeliveryMethod = SmtpDeliveryMethod.Network,
          UseDefaultCredentials = false,
          Credentials = new NetworkCredential(_email, _appPassword)
        };

        client.Send(message);
    }
  }
}
