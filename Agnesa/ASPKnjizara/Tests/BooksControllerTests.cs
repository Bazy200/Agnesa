using ASPKnjizara.API.Controllers;
using ASPKnjizara.DataAccess;
using Application.DTO;
using Application.Exceptions;
using Domain;
using FluentAssertions;
using FluentValidation;
using Implementation;
using Implementation.UseCases.Commands.Books;
using Implementation.UseCases.Queries.Book;
using Implementation.Validation;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Tests
{
    public class BooksControllerTests : IDisposable
    {
        private readonly ASPContext ctx = new ASPContext();
        private readonly List<int> createdBookIds = new List<int>();
        private readonly List<int> createdOrderIds = new List<int>();
        private readonly List<int> createdCategoryIds = new List<int>();
        private readonly List<int> createdPublisherIds = new List<int>();
        private readonly List<int> createdAuthorIds = new List<int>();
        private readonly List<int> createdUserIds = new List<int>();

        private static FakeApplicationUser AdminUser() => new FakeApplicationUser
        {
            Id = 1,
            Email = "admin@agnesa.rs",
            AllowedUseCases = new[] { "search-books", "get-book", "create-book", "edit-book", "delete-book" }
        };

        private BooksController Controller(FakeApplicationUser user) => new BooksController(new UseCaseHandler(user, ctx));

        private Book TrackedBook(string? nameMarker = null, decimal price = 1500, int quantity = 5)
        {
            var book = TestDataFactory.CreateBook(ctx, nameMarker, price, quantity);
            createdBookIds.Add(book.Id);
            createdCategoryIds.Add(book.CategoryId);
            createdPublisherIds.Add(book.PublisherId);
            createdAuthorIds.Add(book.AuthorId);
            return book;
        }

        [Fact]
        public void Get_ReturnsMatchingBook_ByKeyword()
        {
            var marker = $"Marker-{Guid.NewGuid():N}";
            var book = TrackedBook(nameMarker: marker);
            var user = AdminUser();

            var result = Controller(user).Get(new EfGetBooksQuery(ctx), new BookSearchDTO { Keyword = marker });

            var okResult = result as OkObjectResult;
            okResult.Should().NotBeNull();

            var response = okResult!.Value as PagedResponse<BookDTO>;
            response.Should().NotBeNull();
            response!.Items.Should().ContainSingle(x => x.Id == book.Id);
        }

        [Fact]
        public void Get_ReturnsBookDetails_WhenBookExists()
        {
            var book = TrackedBook();
            var user = AdminUser();

            var result = Controller(user).Get(book.Id, new EfGetSingleBookQuery(ctx, user));

            var okResult = result as OkObjectResult;
            okResult.Should().NotBeNull();

            var detail = okResult!.Value as BookDetailDTO;
            detail.Should().NotBeNull();
            detail!.Id.Should().Be(book.Id);
        }

        [Fact]
        public void Get_ThrowsEntityNotFoundException_WhenBookDoesNotExist()
        {
            var user = AdminUser();
            var controller = Controller(user);

            Action act = () => controller.Get(-1, new EfGetSingleBookQuery(ctx, user));

            act.Should().Throw<EntityNotFoundException>();
        }

        [Fact]
        public void Post_PersistsBook_WhenDataIsValid()
        {
            var category = TestDataFactory.CreateCategory(ctx);
            var publisher = TestDataFactory.CreatePublisher(ctx);
            var author = TestDataFactory.CreateAuthor(ctx);
            createdCategoryIds.Add(category.Id);
            createdPublisherIds.Add(publisher.Id);
            createdAuthorIds.Add(author.Id);

            var dto = new BookInputDTO
            {
                Name = "Nova test knjiga",
                ArticleCode = Guid.NewGuid().ToString("N"),
                Description = "Dovoljno dugacak opis za validaciju.",
                Isbn = TestDataFactory.UniqueIsbn(),
                NumberOfPages = 150,
                PublicationYear = 2022,
                CategoryId = category.Id,
                PublisherId = publisher.Id,
                AuthorId = author.Id,
                Price = 2000,
                Quantity = 3
            };

            var result = Controller(AdminUser()).Post(dto, new EfCreateBookCommand(ctx, new BookValidation(ctx)));

            result.Should().BeOfType<StatusCodeResult>();

            var persisted = ctx.Books.FirstOrDefault(x => x.ArticleCode == dto.ArticleCode);
            persisted.Should().NotBeNull();
            createdBookIds.Add(persisted!.Id);
            persisted.Name.Should().Be(dto.Name);
        }

        [Fact]
        public void Post_ThrowsValidationException_WhenNameIsEmpty()
        {
            var category = TestDataFactory.CreateCategory(ctx);
            var publisher = TestDataFactory.CreatePublisher(ctx);
            var author = TestDataFactory.CreateAuthor(ctx);
            createdCategoryIds.Add(category.Id);
            createdPublisherIds.Add(publisher.Id);
            createdAuthorIds.Add(author.Id);

            var dto = new BookInputDTO
            {
                Name = "",
                ArticleCode = Guid.NewGuid().ToString("N"),
                Description = "Dovoljno dugacak opis za validaciju.",
                Isbn = TestDataFactory.UniqueIsbn(),
                NumberOfPages = 150,
                PublicationYear = 2022,
                CategoryId = category.Id,
                PublisherId = publisher.Id,
                AuthorId = author.Id,
                Price = 2000,
                Quantity = 3
            };

            var controller = Controller(AdminUser());

            Action act = () => controller.Post(dto, new EfCreateBookCommand(ctx, new BookValidation(ctx)));

            act.Should().Throw<ValidationException>();
            ctx.Books.Any(x => x.ArticleCode == dto.ArticleCode).Should().BeFalse();
        }

        [Fact]
        public void Put_UpdatesBookAndAddsNewPrice_WhenDataIsValid()
        {
            var book = TrackedBook(price: 1000);
            var priceCountBefore = book.Prices.Count;

            var dto = new EditBookDTO
            {
                Id = book.Id,
                Name = "Izmenjen naziv",
                ArticleCode = book.ArticleCode,
                Description = book.Description,
                Isbn = book.Isbn,
                NumberOfPages = book.NumberOfPages,
                PublicationYear = book.PublicationYear,
                CategoryId = book.CategoryId,
                PublisherId = book.PublisherId,
                AuthorId = book.AuthorId,
                Price = 2500,
                Quantity = book.Quantity
            };

            var result = Controller(AdminUser()).Put(book.Id, dto, new EfEditBookCommand(ctx, new EditBookValidation(ctx)));

            result.Should().BeOfType<StatusCodeResult>();

            var updated = ctx.Books.Find(book.Id);
            updated!.Name.Should().Be("Izmenjen naziv");
            updated.Prices.Count.Should().Be(priceCountBefore + 1);
        }

        [Fact]
        public void Put_ThrowsEntityNotFoundException_WhenBookDoesNotExist()
        {
            var dto = new EditBookDTO
            {
                Id = -1,
                Name = "Ne postoji",
                ArticleCode = Guid.NewGuid().ToString("N"),
                Description = "Dovoljno dugacak opis za validaciju.",
                Isbn = TestDataFactory.UniqueIsbn(),
                NumberOfPages = 100,
                PublicationYear = 2020,
                CategoryId = 1,
                PublisherId = 1,
                AuthorId = 1,
                Price = 1000,
                Quantity = 1
            };

            var controller = Controller(AdminUser());

            Action act = () => controller.Put(-1, dto, new EfEditBookCommand(ctx, new EditBookValidation(ctx)));

            act.Should().Throw<EntityNotFoundException>();
        }

        [Fact]
        public void Delete_RemovesBook_WhenNoOrdersExist()
        {
            var book = TrackedBook();

            var result = Controller(AdminUser()).Delete(book.Id, new EfDeleteBookCommand(ctx));

            result.Should().BeOfType<StatusCodeResult>();
            ctx.Books.Find(book.Id).Should().BeNull();
            createdBookIds.Remove(book.Id);
        }

        [Fact]
        public void Delete_SoftDeletesBook_WhenOrderItemsExist()
        {
            var book = TrackedBook();
            var user = TestDataFactory.CreateUser(ctx);
            createdUserIds.Add(user.Id);
            var order = TestDataFactory.CreateOrderWithItem(ctx, user, book);
            createdOrderIds.Add(order.Id);

            var result = Controller(AdminUser()).Delete(book.Id, new EfDeleteBookCommand(ctx));

            result.Should().BeOfType<StatusCodeResult>();

            var deleted = ctx.Books.Find(book.Id);
            deleted.Should().NotBeNull();
            deleted!.DeletedAt.Should().NotBeNull();
        }

        public void Dispose()
        {
            try
            {
                ctx.OrderItems.RemoveRange(ctx.OrderItems.Where(x => createdOrderIds.Contains(x.OrderId)));
                ctx.SaveChanges();
                ctx.Orders.RemoveRange(ctx.Orders.Where(x => createdOrderIds.Contains(x.Id)));
                ctx.SaveChanges();
                ctx.Prices.RemoveRange(ctx.Prices.Where(x => createdBookIds.Contains(x.BookId)));
                ctx.Discounts.RemoveRange(ctx.Discounts.Where(x => createdBookIds.Contains(x.BookId)));
                ctx.SaveChanges();
                ctx.Books.RemoveRange(ctx.Books.Where(x => createdBookIds.Contains(x.Id)));
                ctx.SaveChanges();
                ctx.Users.RemoveRange(ctx.Users.Where(x => createdUserIds.Contains(x.Id)));
                ctx.SaveChanges();
                ctx.Categories.RemoveRange(ctx.Categories.Where(x => createdCategoryIds.Contains(x.Id)));
                ctx.Publishers.RemoveRange(ctx.Publishers.Where(x => createdPublisherIds.Contains(x.Id)));
                ctx.Authors.RemoveRange(ctx.Authors.Where(x => createdAuthorIds.Contains(x.Id)));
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
