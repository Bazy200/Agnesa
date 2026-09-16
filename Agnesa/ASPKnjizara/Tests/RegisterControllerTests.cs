using ASPKnjizara.API.Controllers;
using ASPKnjizara.DataAccess;
using Application.Commands;
using Application.Commands.Users;
using Application.DTO;
using Application.Exceptions;
using Domain;
using FluentAssertions;
using FluentValidation;
using Implementation;
using Implementation.Emails;
using Implementation.UseCases.Commands.Users;
using Implementation.Validation;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Tests
{
    public class RegisterControllerTests : IDisposable
    {
        private readonly ASPContext ctx = new ASPContext();
        private readonly List<int> createdUserIds = new List<int>();

        private static FakeApplicationUser AnonymousUser() => new FakeApplicationUser
        {
            Id = 0,
            Email = "guest@gmail.com",
            AllowedUseCases = new[] { "register-user", "account-activation" }
        };

        private RegisterController Controller() => new RegisterController(ctx, new UseCaseHandler(AnonymousUser(), ctx));

        private IRegisterUserCommand RegisterCommand() =>
            new EfRegisterUserCommand(ctx, new RegsiterValidation(ctx), new FakeEmailSender(), new EmailTemplateComposer());

        private IActivateAccountCommand ActivateCommand() =>
            new EfActivateAccountCommand(ctx, new FakeEmailSender(), new EmailTemplateComposer());

        [Fact]
        public void Post_CreatesUnactivatedUser_WhenDataIsValid()
        {
            var city = ctx.Cities.First();
            var dto = new RegisterUserDTO
            {
                FirstName = "Marko",
                LastName = "Markovic",
                Email = $"marko.{Guid.NewGuid()}@agnesa.rs",
                Password = "Test123!",
                Phone = "0600000000",
                Address = "Test adresa 1",
                CityId = city.Id
            };

            var result = Controller().Post(RegisterCommand(), dto);

            result.Should().BeOfType<CreatedResult>();

            var persisted = ctx.Users.FirstOrDefault(x => x.Email == dto.Email);
            persisted.Should().NotBeNull();
            createdUserIds.Add(persisted!.Id);

            persisted.ActivatedAt.Should().BeNull();
            persisted.ActivationCode.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public void Post_ThrowsValidationException_WhenEmailAlreadyInUse()
        {
            var existing = TestDataFactory.CreateUser(ctx);
            createdUserIds.Add(existing.Id);
            var city = ctx.Cities.First();

            var dto = new RegisterUserDTO
            {
                FirstName = "Marko",
                LastName = "Markovic",
                Email = existing.Email,
                Password = "Test123!",
                Phone = "0600000000",
                Address = "Test adresa 1",
                CityId = city.Id
            };

            var controller = Controller();

            Action act = () => controller.Post(RegisterCommand(), dto);

            act.Should().Throw<ValidationException>();
        }

        [Fact]
        public void Activate_ActivatesUser_WhenCodeIsValid()
        {
            var user = TestDataFactory.CreateUser(ctx, activated: false);
            user.ActivationCode = Guid.NewGuid().ToString();
            user.RegisteredAt = DateTime.UtcNow;
            ctx.SaveChanges();
            createdUserIds.Add(user.Id);

            var result = Controller().Activate(user.ActivationCode, ActivateCommand());

            result.Should().BeOfType<OkResult>();

            var activated = ctx.Users.Find(user.Id);
            activated!.ActivatedAt.Should().NotBeNull();
            activated.ActivationCode.Should().BeNull();
        }

        [Fact]
        public void Activate_ThrowsEntityNotFoundException_WhenCodeDoesNotExist()
        {
            var controller = Controller();

            Action act = () => controller.Activate(Guid.NewGuid().ToString(), ActivateCommand());

            act.Should().Throw<EntityNotFoundException>();
        }

        [Fact]
        public void Activate_ThrowsEntityNotFoundException_WhenAccountAlreadyActivated()
        {
            var user = TestDataFactory.CreateUser(ctx, activated: true);
            user.ActivationCode = Guid.NewGuid().ToString();
            user.RegisteredAt = DateTime.UtcNow;
            ctx.SaveChanges();
            createdUserIds.Add(user.Id);

            var controller = Controller();

            Action act = () => controller.Activate(user.ActivationCode, ActivateCommand());

            act.Should().Throw<EntityNotFoundException>();
        }

        public void Dispose()
        {
            try
            {
                ctx.Users.RemoveRange(ctx.Users.Where(x => createdUserIds.Contains(x.Id)));
                ctx.SaveChanges();
            }
            catch
            {
            }
            finally
            {
                ctx.Dispose();
            }
        }
    }
}
