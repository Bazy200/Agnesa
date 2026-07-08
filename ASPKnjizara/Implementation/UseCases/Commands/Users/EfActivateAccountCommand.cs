using Application.Commands;
using Application.Emails;
using Application.Exceptions;
using ASPKnjizara.DataAccess;
using Domain;
using Implementation.Emails;
using System;
using System.Collections.Generic;
using System.Text;

namespace Implementation.UseCases.Commands.Users
{
  public class EfActivateAccountCommand : EfUseCase, IActivateAccountCommand
  {
    private IEmailSender _sender;
    private EmailTemplateComposer _composer;
    public EfActivateAccountCommand(ASPContext context, IEmailSender sender, EmailTemplateComposer composer)
      : base(context)
    {
      _sender = sender;
      _composer = composer;
    }

    public string Id => "account-activation";

    public string Name => "Account activation";

    public void Execute(string data)
    {
      var user = _context.Users.FirstOrDefault(x => x.ActivationCode == data);

      if(user == null)
      {
        throw new EntityNotFoundException("Users", 0);
      }

      if (user.ActivatedAt.HasValue)
      {
        throw new EntityNotFoundException("User",0);
      }

      if ((DateTime.UtcNow - user.RegisteredAt.Value).TotalMinutes > 15)
      {
        throw new EntityNotFoundException("User",0);
      }

      user.ActivatedAt = DateTime.UtcNow;
      user.ActivationCode = null;
      _context.SaveChanges();

      var html = _composer.GetTemplateContent(EmailTemplate.Activation, user);
      _sender.SendEmail(user.Email, "Account activated", html);

    }
  }
}
