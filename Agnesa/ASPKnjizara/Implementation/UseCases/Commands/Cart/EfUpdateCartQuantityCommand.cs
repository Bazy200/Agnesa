using Application;
using Application.Commands.Cart;
using Application.DTO;
using Application.Exceptions;
using ASPKnjizara.DataAccess;
using FluentValidation;
using FluentValidation.Results;

namespace Implementation.UseCases.Commands.Cart
{
    public class EfUpdateCartQuantityCommand : EfUseCase, IUpdateCartQuantityCommand
    {
        private readonly IApplicationUser _user;

        public EfUpdateCartQuantityCommand(ASPContext context, IApplicationUser user)
              : base(context)
        {
            _user = user;
        }

        public string Id => "update-cart-quantity";
        public string Name => "Update cart quantity";

        public void Execute(UpdateCartQuantityDTO data)
        {
            if (data.Quantity < 1)
                throw new ValidationException(new[] { new ValidationFailure("quantity", "Količina mora biti veća od 0") });

            var item = _context.Carts.Find(data.Id);

            if (item == null || item.UserId != _user.Id)
                throw new EntityNotFoundException("CartItem", data.Id);

            item.Quantity = data.Quantity;
            _context.SaveChanges();
        }
    }
}
