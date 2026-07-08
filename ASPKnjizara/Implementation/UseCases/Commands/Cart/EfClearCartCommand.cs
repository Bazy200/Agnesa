using Application.Commands.Cart;
using ASPKnjizara.DataAccess;
using Implementation.UseCases;

namespace Implementation.UseCases.Commands.Cart
{
    public class EfClearCartCommand : EfUseCase, IClearCartCommand
    {
        public EfClearCartCommand(ASPContext context) : base(context)
        {
        }

        public string Id => "clear-cart";
        public string Name => "Clear cart";

        public void Execute(int userId)
        {
            var items = _context.Carts.Where(x => x.UserId == userId).ToList();

            _context.Carts.RemoveRange(items);
            _context.SaveChanges();
        }
    }
}
