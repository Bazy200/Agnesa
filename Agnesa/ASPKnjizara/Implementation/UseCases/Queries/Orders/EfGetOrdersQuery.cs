using Application.DTO;
using Application.Extensions;
using Application.Queries.Orders;
using ASPKnjizara.DataAccess;

namespace Implementation.UseCases.Queries.Orders
{
  public class EfGetOrdersQuery : EfUseCase, IGetOrdersQuery
  {
    public EfGetOrdersQuery(ASPContext context)
      : base(context)
    {
    }

    public string Id => "get-orders";

    public string Name => "Get orders";

    public PagedResponse<OrderDTO> Execute(OrderSearchDTO request)
    {
      var query = _context.Orders.AsQueryable();

      if (!string.IsNullOrEmpty(request.keyword))
      {
        query = query.Where(x =>
          x.User.FirstName.Contains(request.keyword) ||
          x.User.LastName.Contains(request.keyword));
      }

      var data = query
            .OrderByDescending(x => x.Date)
            .Paginate(request, x => new OrderDTO
            {
              Id = x.Id,
              Date = x.Date,
              Status = x.Status.Name,
              User = x.User.FirstName + " " + x.User.LastName,
              Price = x.OrderItems.Sum(i => i.Price * i.Quantity),
              BookNumber = x.OrderItems.Sum(i => i.Quantity)
            });

      return data;
    }
  }
}
