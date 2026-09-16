using ASPKnjizara.API.Controllers;
using ASPKnjizara.DataAccess;
using Application.DTO;
using Application.Exceptions;
using Domain;
using FluentAssertions;
using FluentValidation;
using Implementation;
using Implementation.UseCases.Commands.Cart;
using Implementation.UseCases.Queries.Cart;
using Implementation.Validation;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Tests
{
    public class CartControllerTests : IDisposable
    {
        private static readonly string[] CartUseCases = { "get-cart", "add-to-cart", "update-cart-quantity", "remove-from-cart", "clear-cart" };

        private readonly ASPContext ctx = new ASPContext();
        private readonly List<int> createdBookIds = new List<int>();
        private readonly List<int> createdCategoryIds = new List<int>();
        private readonly List<int> createdPublisherIds = new List<int>();
        private readonly List<int> createdAuthorIds = new List<int>();
        private readonly List<int> createdUserIds = new List<int>();

        private FakeApplicationUser TrackedUser()
        {
            var user = TestDataFactory.CreateUser(ctx);
            createdUserIds.Add(user.Id);
            return new FakeApplicationUser { Id = user.Id, Email = user.Email, AllowedUseCases = CartUseCases };
        }

        private Book TrackedBook(int quantity = 5)
        {
            var book = TestDataFactory.CreateBook(ctx, quantity: quantity);
            createdBookIds.Add(book.Id);
            createdCategoryIds.Add(book.CategoryId);
            createdPublisherIds.Add(book.PublisherId);
            createdAuthorIds.Add(book.AuthorId);
            return book;
        }

        private CartController Controller(FakeApplicationUser user) => new CartController(new UseCaseHandler(user, ctx));

        [Fact]
        public void Post_AddsNewCartItem_WhenBookNotAlreadyInCart()
        {
            var user = TrackedUser();
            var book = TrackedBook();

            var result = Controller(user).Post(
                new AddToCartDTO { BookId = book.Id, Quantity = 2 },
                new EfAddToCartCommand(ctx, user, new AddToCartValidation(ctx)));

            result.Should().BeOfType<StatusCodeResult>();

            var cartItem = ctx.Carts.FirstOrDefault(x => x.UserId == user.Id && x.BookId == book.Id);
            cartItem.Should().NotBeNull();
            cartItem!.Quantity.Should().Be(2);
        }

        [Fact]
        public void Post_IncreasesQuantity_WhenBookAlreadyInCart()
        {
            var user = TrackedUser();
            var book = TrackedBook();
            var command = new EfAddToCartCommand(ctx, user, new AddToCartValidation(ctx));
            var controller = Controller(user);

            controller.Post(new AddToCartDTO { BookId = book.Id, Quantity = 1 }, command);
            controller.Post(new AddToCartDTO { BookId = book.Id, Quantity = 2 }, command);

            var cartItem = ctx.Carts.First(x => x.UserId == user.Id && x.BookId == book.Id);
            cartItem.Quantity.Should().Be(3);
        }

        [Fact]
        public void Post_ThrowsValidationException_WhenQuantityExceedsStock()
        {
            var user = TrackedUser();
            var book = TrackedBook(quantity: 2);
            var controller = Controller(user);

            Action act = () => controller.Post(
                new AddToCartDTO { BookId = book.Id, Quantity = 5 },
                new EfAddToCartCommand(ctx, user, new AddToCartValidation(ctx)));

            act.Should().Throw<ValidationException>();
            ctx.Carts.Any(x => x.UserId == user.Id && x.BookId == book.Id).Should().BeFalse();
        }

        [Fact]
        public void Get_ReturnsOnlyCurrentUsersCartItems()
        {
            var user = TrackedUser();
            var otherUser = TrackedUser();
            var book = TrackedBook();

            Controller(user).Post(new AddToCartDTO { BookId = book.Id, Quantity = 1 }, new EfAddToCartCommand(ctx, user, new AddToCartValidation(ctx)));
            Controller(otherUser).Post(new AddToCartDTO { BookId = book.Id, Quantity = 1 }, new EfAddToCartCommand(ctx, otherUser, new AddToCartValidation(ctx)));

            var ownCartId = ctx.Carts.First(x => x.UserId == user.Id).Id;
            var otherCartId = ctx.Carts.First(x => x.UserId == otherUser.Id).Id;

            var result = Controller(user).Get(new EfGetCartQuery(ctx, user), user);

            var okResult = result as OkObjectResult;
            okResult.Should().NotBeNull();

            var items = okResult!.Value as IEnumerable<CartItemDTO>;
            items.Should().NotBeNull();
            items!.Select(x => x.Id).Should().Contain(ownCartId).And.NotContain(otherCartId);
        }

        [Fact]
        public void Put_UpdatesQuantity_WhenItemBelongsToUser()
        {
            var user = TrackedUser();
            var book = TrackedBook();
            Controller(user).Post(new AddToCartDTO { BookId = book.Id, Quantity = 1 }, new EfAddToCartCommand(ctx, user, new AddToCartValidation(ctx)));
            var cartItem = ctx.Carts.First(x => x.UserId == user.Id && x.BookId == book.Id);

            var result = Controller(user).Put(cartItem.Id, new UpdateCartQuantityDTO { Quantity = 4 }, new EfUpdateCartQuantityCommand(ctx, user));

            result.Should().BeOfType<NoContentResult>();
            ctx.Carts.Find(cartItem.Id)!.Quantity.Should().Be(4);
        }

        [Fact]
        public void Put_ThrowsEntityNotFoundException_WhenItemBelongsToAnotherUser()
        {
            var owner = TrackedUser();
            var intruder = TrackedUser();
            var book = TrackedBook();
            Controller(owner).Post(new AddToCartDTO { BookId = book.Id, Quantity = 1 }, new EfAddToCartCommand(ctx, owner, new AddToCartValidation(ctx)));
            var cartItem = ctx.Carts.First(x => x.UserId == owner.Id && x.BookId == book.Id);

            var controller = Controller(intruder);

            Action act = () => controller.Put(cartItem.Id, new UpdateCartQuantityDTO { Quantity = 4 }, new EfUpdateCartQuantityCommand(ctx, intruder));

            act.Should().Throw<EntityNotFoundException>();
        }

        [Fact]
        public void Delete_RemovesCartItem_WhenItemExists()
        {
            var user = TrackedUser();
            var book = TrackedBook();
            Controller(user).Post(new AddToCartDTO { BookId = book.Id, Quantity = 1 }, new EfAddToCartCommand(ctx, user, new AddToCartValidation(ctx)));
            var cartItem = ctx.Carts.First(x => x.UserId == user.Id && x.BookId == book.Id);

            var result = Controller(user).Delete(cartItem.Id, new EfRemoveFromCartCommand(ctx, user));

            result.Should().BeOfType<StatusCodeResult>();
            ctx.Carts.Find(cartItem.Id).Should().BeNull();
        }

        [Fact]
        public void Clear_RemovesAllCartItemsForUser()
        {
            var user = TrackedUser();
            var bookOne = TrackedBook();
            var bookTwo = TrackedBook();
            var addCommand = new EfAddToCartCommand(ctx, user, new AddToCartValidation(ctx));
            Controller(user).Post(new AddToCartDTO { BookId = bookOne.Id, Quantity = 1 }, addCommand);
            Controller(user).Post(new AddToCartDTO { BookId = bookTwo.Id, Quantity = 1 }, addCommand);

            var result = Controller(user).Clear(new EfClearCartCommand(ctx), user);

            result.Should().BeOfType<StatusCodeResult>();
            ctx.Carts.Any(x => x.UserId == user.Id).Should().BeFalse();
        }

        public void Dispose()
        {
            try
            {
                ctx.Carts.RemoveRange(ctx.Carts.Where(x => createdUserIds.Contains(x.UserId)));
                ctx.SaveChanges();
                ctx.Prices.RemoveRange(ctx.Prices.Where(x => createdBookIds.Contains(x.BookId)));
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
