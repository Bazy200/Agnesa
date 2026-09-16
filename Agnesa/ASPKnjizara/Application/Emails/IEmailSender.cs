using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Emails
{
  public interface IEmailSender
  {
    void SendEmail(string recipient, string subject, string htmlContent); 
  }
}
