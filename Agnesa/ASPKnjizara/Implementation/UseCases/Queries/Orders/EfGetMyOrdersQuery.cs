using Application;
using Application.DTO;
using Application.Extensions;
using Application.Queries.Orders;
using ASPKnjizara.DataAccess;

namespace Implementation.UseCases.Queries.Orders
{
    public class EfGetMyOrdersQuery : EfUseCase, IGetMyOrdersQuery
    {
        private readonly IApplicationUser _user;

        public EfGetMyOrdersQuery(ASPContext context, IApplicationUser user)
            : base(context)
        {
            _user = user;
        }

        public string Id => "get-my-orders";

        public string Name => "Get My Orders";

        public PagedResponse<OrderDTO> Execute(PageSearch search)
        {
            return _context.Orders
                .Where(x => x.UserId == _user.Id)
                .OrderByDescending(x => x.Date)
                .Paginate(search, x => new OrderDTO
                {
                    Id = x.Id,
                    Date = x.Date,
                    Status = x.Status.Name,
                    User = x.User.FirstName + " " + x.User.LastName,
                    Price = x.OrderItems.Sum(i => i.Price * i.Quantity),
                    BookNumber = x.OrderItems.Sum(i => i.Quantity)
                });
        }
    }
}
