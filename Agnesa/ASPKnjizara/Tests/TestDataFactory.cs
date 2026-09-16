using Application;
using Application.Emails;
using ASPKnjizara.DataAccess;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Tests
{
    internal class FakeApplicationUser : IApplicationUser
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public IEnumerable<string> AllowedUseCases { get; set; } = new List<string>();
    }

    internal class FakeEmailSender : IEmailSender
    {
        public void SendEmail(string recipient, string subject, string htmlContent)
        {
        }
    }

    internal static class TestDataFactory
    {
        public static string UniqueIsbn() => Guid.NewGuid().ToString("N").Substring(0, 13);

        public static User CreateUser(ASPContext ctx, bool activated = true)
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
                ActivatedAt = activated ? DateTime.UtcNow : null
            };

            ctx.Users.Add(user);
            ctx.SaveChanges();

            return user;
        }

        public static Category CreateCategory(ASPContext ctx)
        {
            var category = new Category { Name = $"Test kategorija {Guid.NewGuid()}" };
            ctx.Categories.Add(category);
            ctx.SaveChanges();
            return category;
        }

        public static Publisher CreatePublisher(ASPContext ctx)
        {
            var publisher = new Publisher { Name = $"Test izdavac {Guid.NewGuid()}" };
            ctx.Publishers.Add(publisher);
            ctx.SaveChanges();
            return publisher;
        }

        public static Autor CreateAuthor(ASPContext ctx)
        {
            var author = new Autor
            {
                FirstName = "Test",
                LastName = "Autor",
                Biography = "Test biografija autora.",
                BirthYear = 1950,
                Nationality = "Srpska"
            };
            ctx.Authors.Add(author);
            ctx.SaveChanges();
            return author;
        }

        public static Book CreateBook(ASPContext ctx, string? nameMarker = null, decimal price = 1500, int quantity = 5)
        {
            var category = CreateCategory(ctx);
            var publisher = CreatePublisher(ctx);
            var author = CreateAuthor(ctx);

            var book = new Book
            {
                Name = nameMarker ?? $"Test knjiga {Guid.NewGuid()}",
                ArticleCode = Guid.NewGuid().ToString("N"),
                Description = "Test opis knjige, dovoljno dugacak da prodje validaciju.",
                Isbn = UniqueIsbn(),
                NumberOfPages = 200,
                PublicationYear = 2020,
                Quantity = quantity,
                CategoryId = category.Id,
                PublisherId = publisher.Id,
                AuthorId = author.Id
            };

            book.Prices.Add(new Price { Amount = price, Date = DateTime.UtcNow });

            ctx.Books.Add(book);
            ctx.SaveChanges();
            return book;
        }

        public static Order CreateOrderWithItem(ASPContext ctx, User user, Book book)
        {
            var status = ctx.Statuses.First();

            var order = new Order
            {
                Date = DateTime.UtcNow,
                StatusId = status.Id,
                UserId = user.Id
            };

            order.OrderItems.Add(new OrderItem
            {
                BookId = book.Id,
                Quantity = 1,
                Price = book.Prices.First().Amount
            });

            ctx.Orders.Add(order);
            ctx.SaveChanges();
            return order;
        }
    }
}
