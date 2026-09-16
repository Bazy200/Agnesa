using Application;
using Application.Exceptions;
using ASPKnjizara.DataAccess;
using FluentAssertions;
using Implementation;
using System;
using System.Collections.Generic;
using Xunit;

namespace Tests
{
    public class UseCaseHandlerTests
    {
        private class FakeUser : IApplicationUser
        {
            public int Id { get; set; }
            public string Email { get; set; } = string.Empty;
            public IEnumerable<string> AllowedUseCases { get; set; } = new List<string>();
        }

        private class FakeUseCase : IUseCase
        {
            public string Id { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
        }

        [Fact]
        public void Authorization_ThrowsUnauthorizedUseCaseException_When_UseCaseNotInAllowedList()
        {
            var user = new FakeUser
            {
                Id = 1,
                Email = "test@agnesa.rs",
                AllowedUseCases = new[] { "search-books" }
            };
            var useCase = new FakeUseCase { Id = "create-book", Name = "Create Book" };

            using var ctx = new ASPContext();
            var handler = new UseCaseHandler(user, ctx);

            Action act = () => handler.Authorization(useCase);

            act.Should().Throw<UnauthorizedUseCaseException>()
               .WithMessage("*test@agnesa.rs*Create Book*");
        }

        [Fact]
        public void Authorization_DoesNotThrow_When_UseCaseIsInAllowedList()
        {
            var user = new FakeUser
            {
                Id = 1,
                Email = "test@agnesa.rs",
                AllowedUseCases = new[] { "create-book", "search-books" }
            };
            var useCase = new FakeUseCase { Id = "create-book", Name = "Create Book" };

            using var ctx = new ASPContext();
            var handler = new UseCaseHandler(user, ctx);

            Action act = () => handler.Authorization(useCase);

            act.Should().NotThrow();
        }
    }
}
