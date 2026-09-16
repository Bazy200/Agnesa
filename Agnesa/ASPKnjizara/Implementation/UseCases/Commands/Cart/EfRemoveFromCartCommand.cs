using Application;
using Application.Commands.Cart;
using Application.Exceptions;
using ASPKnjizara.DataAccess;
using Implementation.UseCases;

namespace Implementation.UseCases.Commands.Cart
{
    public class EfRemoveFromCartCommand : EfUseCase, IRemoveFromCartCommand
    {
        private readonly IApplicationUser _user;

        public EfRemoveFromCartCommand(ASPContext context, IApplicationUser user) : base(context)
        {
            _user = user;
        }

        public string Id => "remove-from-cart";
        public string Name => "Remove from cart";

        public void Execute(int cartId)
        {
            var item = _context.Carts.FirstOrDefault(x => x.Id == cartId && x.UserId == _user.Id);

            if(item == null)
            {
                throw new EntityNotFoundException("Cart item", cartId);
            } 


            _context.Carts.Remove(item);
            _context.SaveChanges();
        }
    }
}
