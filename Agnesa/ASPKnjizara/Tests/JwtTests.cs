using ASPKnjizara.API;
using ASPKnjizara.API.Controllers;
using ASPKnjizara.API.JWT;
using ASPKnjizara.DataAccess;
using Domain;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Tests
{
    public class JwtTests : IDisposable
    {
        private readonly ASPContext ctx = new ASPContext();
        private readonly List<User> createdUsers = new List<User>();
        private readonly List<AuthToken> createdTokens = new List<AuthToken>();

        private AuthController Controller
        {
            get
            {
                var settings = new AppSettings
                {
                    JwtSettings = new JwtSettings
                    {
                        RefreshTokenHours = 154,
                        DurationSeconds = 600,
                        SecretKey = "TEST123143325341234214TEST1232131231231ASPKnjizara",
                        Issuer = "Agnesa"
                    }
                };
                var jwtHandler = new JwtHandler(ctx, settings);

                var controller = new AuthController(ctx, jwtHandler);
                return controller;
            }
        }

        private User CreateTestUser()
        {
            var role = ctx.Roles.First();
            var city = ctx.Cities.First();

            var user = new User
            {
                FirstName = "Test",
                LastName = "Korisnik",
                Email = $"test.{Guid.NewGuid()}@agnesa.rs",
                Password = BCrypt.Net.BCrypt.HashPassword("Test123!"),
                Phone = "0600000000",
                Address = "Test adresa 1",
                CityId = city.Id,
                RoleId = role.Id,
                ActivatedAt = DateTime.UtcNow
            };

            ctx.Users.Add(user);
            ctx.SaveChanges();

            createdUsers.Add(user);
            return user;
        }

        [Fact]
        public void Refresh_Returns404_When_RefreshTokenDoesntExist()
        {
            var dto = new RefreshTokenRequest
            {
                refreshToken = Guid.NewGuid().ToString()
            };

            var result = Controller.Refresh(dto);

            (result is NotFoundResult).Should().BeTrue();
        }

        [Fact]
        public void Refresh_Returns401_When_TokenHasExpired()
        {
            var user = CreateTestUser();
            var tokenId = Guid.NewGuid().ToString();

            var authToken = new AuthToken
            {
                Expires_at = DateTime.UtcNow.AddSeconds(-3),
                UserId = user.Id,
                Created_at = DateTime.UtcNow.AddDays(-7),
                TokenId = tokenId
            };

            ctx.AuthTokens.Add(authToken);
            ctx.SaveChanges();
            createdTokens.Add(authToken);

            var result = Controller.Refresh(new RefreshTokenRequest { refreshToken = tokenId });

            result.Should().BeOfType<UnauthorizedResult>();
        }

        [Fact]
        public void Refresh_Returns401_When_TokenIsInvalidated()
        {
            var user = CreateTestUser();
            var tokenId = Guid.NewGuid().ToString();

            var authToken = new AuthToken
            {
                Expires_at = DateTime.UtcNow.AddSeconds(30),
                UserId = user.Id,
                Created_at = DateTime.UtcNow.AddDays(-7),
                TokenId = tokenId,
                Invalidated_at = DateTime.UtcNow.AddSeconds(-10)
            };

            ctx.AuthTokens.Add(authToken);
            ctx.SaveChanges();
            createdTokens.Add(authToken);

            var result = Controller.Refresh(new RefreshTokenRequest { refreshToken = tokenId });

            result.Should().BeOfType<UnauthorizedResult>();
        }

        [Fact]
        public void Refresh_ReturnsNewTokenAndRefreshToken_When_RefreshTokenIsValid()
        {
            var user = CreateTestUser();
            var tokenId = Guid.NewGuid().ToString();

            var authJwtToken = new AuthToken
            {
                Expires_at = DateTime.UtcNow.AddSeconds(5),
                UserId = user.Id,
                Created_at = DateTime.UtcNow.AddMinutes(-10),
                TokenId = Guid.NewGuid().ToString()
            };

            var authRefreshToken = new AuthToken
            {
                Expires_at = DateTime.UtcNow.AddSeconds(30),
                UserId = user.Id,
                Created_at = DateTime.UtcNow.AddDays(-7),
                TokenId = tokenId,
                JwtToken = authJwtToken
            };

            ctx.AuthTokens.Add(authRefreshToken);
            ctx.SaveChanges();
            createdTokens.Add(authRefreshToken);
            createdTokens.Add(authJwtToken);

            var result = Controller.Refresh(new RefreshTokenRequest { refreshToken = tokenId });

            result.Should().BeOfType<OkObjectResult>();

            var tokenResponse = (result as OkObjectResult)?.Value as JwtTokenResponse;

            tokenResponse.Should().NotBeNull();
            tokenResponse!.Token.Should().NotBeNullOrEmpty();
            tokenResponse.refreshToken.Should().NotBeNullOrEmpty();

            var newTokens = ctx.AuthTokens.Where(x => x.UserId == user.Id && !createdTokens.Contains(x));
            createdTokens.AddRange(newTokens);
        }

        [Fact]
        public void Post_Returns401_When_UserDoesntExist()
        {
            var result = Controller.Post(new LoginRequest
            {
                Email = $"nepostojeci.{Guid.NewGuid()}@agnesa.rs",
                Password = "bilokoja"
            });

            result.Should().BeOfType<UnauthorizedObjectResult>();
        }

        [Fact]
        public void Post_Returns401_When_PasswordIsWrong()
        {
            var user = CreateTestUser();

            var result = Controller.Post(new LoginRequest
            {
                Email = user.Email,
                Password = "PogresnaSifra!"
            });

            result.Should().BeOfType<UnauthorizedObjectResult>();
        }

        [Fact]
        public void Post_Returns401_When_AccountNotActivated()
        {
            var role = ctx.Roles.First();
            var city = ctx.Cities.First();

            var user = new User
            {
                FirstName = "Neaktiviran",
                LastName = "Korisnik",
                Email = $"neaktiviran.{Guid.NewGuid()}@agnesa.rs",
                Password = BCrypt.Net.BCrypt.HashPassword("Test123!"),
                Phone = "0600000000",
                Address = "Test adresa 1",
                CityId = city.Id,
                RoleId = role.Id,
                ActivatedAt = null
            };

            ctx.Users.Add(user);
            ctx.SaveChanges();
            createdUsers.Add(user);

            var result = Controller.Post(new LoginRequest
            {
                Email = user.Email,
                Password = "Test123!"
            });

            result.Should().BeOfType<UnauthorizedObjectResult>();
        }

        [Fact]
        public void Post_ReturnsToken_When_CredentialsAreValid()
        {
            var user = CreateTestUser();

            var result = Controller.Post(new LoginRequest
            {
                Email = user.Email,
                Password = "Test123!"
            });

            result.Should().BeOfType<OkObjectResult>();

            var tokenResponse = (result as OkObjectResult)?.Value as JwtTokenResponse;

            tokenResponse.Should().NotBeNull();
            tokenResponse!.Token.Should().NotBeNullOrEmpty();
            tokenResponse.refreshToken.Should().NotBeNullOrEmpty();

            var newTokens = ctx.AuthTokens.Where(x => x.UserId == user.Id);
            createdTokens.AddRange(newTokens);
        }

        public void Dispose()
        {
            try
            {
                ctx.AuthTokens.RemoveRange(ctx.AuthTokens.Where(x => createdTokens.Select(t => t.TokenId).Contains(x.TokenId)));
                ctx.Users.RemoveRange(ctx.Users.Where(x => createdUsers.Select(u => u.Id).Contains(x.Id)));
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
