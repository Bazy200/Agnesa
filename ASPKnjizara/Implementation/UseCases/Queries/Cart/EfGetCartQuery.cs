using Application;
using Application.DTO;
using Application.Queries.Cart;
using ASPKnjizara.DataAccess;
using Implementation.UseCases;

namespace Implementation.UseCases.Queries.Cart
{
    public class EfGetCartQuery : EfUseCase, IGetCartQuery
    {
        private readonly IApplicationUser _user;

        public EfGetCartQuery(ASPContext context, IApplicationUser user) : base(context)
        {
            _user = user;
        }

        public string Id => "get-cart";
        public string Name => "Get cart";

        public IEnumerable<CartItemDTO> Execute(int userId)
        {
            return _context.Carts
                .Where(x => x.UserId == _user.Id)
                .Select(x => new CartItemDTO
                {
                    Id = x.Id,
                    BookId = x.BookId,
                    BookName = x.Book.Name,
                    Image = x.Book.Image,
                    Price = x.Price,
                    Quantity = x.Quantity,
                    CreatedAt = x.CreatedAt
                })
                .ToList();
        }
    }
}
