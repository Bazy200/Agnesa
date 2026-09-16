using Application.Commands.Users;
using Application.DTO;
using Application.Emails;
using ASPKnjizara.DataAccess;
using BCrypt.Net;
using Domain;
using FluentValidation;
using Implementation.Emails;
using Implementation.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Implementation.UseCases.Commands.Users
{
    public class EfRegisterUserCommand : EfUseCase, IRegisterUserCommand
    {
        private readonly RegsiterValidation _validaton;
        private readonly IEmailSender _emailSender;
        private readonly EmailTemplateComposer _composer;
        public EfRegisterUserCommand(ASPContext context, RegsiterValidation validation, IEmailSender emailSender, EmailTemplateComposer composer)
            : base(context)
        {
            _validaton = validation;
            _composer = composer;
            _emailSender = emailSender;
        }

        public string Id => "register-user";

        public string Name => "Register user";

        public void Execute(RegisterUserDTO data)
        {
           _validaton.ValidateAndThrow(data);

            User user = new User();

            user.FirstName = data.FirstName;
            user.LastName = data.LastName;
            user.Email = data.Email;
            user.Phone = data.Phone;
            user.Address = data.Address;
            user.CityId = data.CityId;
            user.Password = BCrypt.Net.BCrypt.HashPassword(data.Password);
            user.ActivationCode = Guid.NewGuid().ToString();
            user.RegisteredAt = DateTime.UtcNow;

            _context.Users.Add(user);

            var html = _composer.GetTemplateContent(EmailTemplate.Register, new
            {
                data.FirstName,
                data.LastName,
                user.ActivationCode
            });

            _emailSender.SendEmail(user.Email, "User registration", html);

            _context.SaveChanges();


        }
    }
}
