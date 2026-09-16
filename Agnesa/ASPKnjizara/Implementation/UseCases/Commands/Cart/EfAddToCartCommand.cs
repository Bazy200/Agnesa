using Application;
using Application.Commands.Cart;
using Application.DTO;
using ASPKnjizara.DataAccess;
using Domain;
using FluentValidation;
using Implementation.UseCases;
using Implementation.Validation;
using System.Net;

namespace Implementation.UseCases.Commands.Cart
{
    public class EfAddToCartCommand : EfUseCase, IAddToCartCommand
    {
        private readonly IApplicationUser _user;
        private readonly AddToCartValidation _validator;

        public EfAddToCartCommand(ASPContext context, IApplicationUser user, AddToCartValidation validator) : base(context)
        {
            _user = user;
            _validator = validator;
        }

        public string Id => "add-to-cart";
        public string Name => "Add to cart";

        public void Execute(AddToCartDTO data)
        {
            _validator.ValidateAndThrow(data);

            var existing = _context.Carts
                .FirstOrDefault(x => x.UserId == _user.Id && x.BookId == data.BookId);

            if (existing != null)
            {
                existing.Quantity += data.Quantity;
            }
            else
            {
                     var currentPrice = _context.Books
                    .Where(x => x.Id == data.BookId)
                    .SelectMany(x => x.Prices)
                    .OrderByDescending(p => p.Date)
                    .Select(p => p.Amount)
                    .FirstOrDefault();

                    var cart = new Domain.Cart();

                    cart.UserId = _user.Id;
                    cart.BookId = data.BookId;
                    cart.Quantity = data.Quantity;
                    cart.Price = currentPrice;
                    cart.CreatedAt = DateTime.UtcNow;

                    _context.Carts.Add(cart);
            }

            _context.SaveChanges();
        }
    }
}
