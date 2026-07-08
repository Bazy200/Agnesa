using Application.DTO;

namespace Application.Queries.Orders
{
  public interface IGetOrdersQuery : IQuery<OrderSearchDTO, PagedResponse<OrderDTO>>
  {
  }
}
