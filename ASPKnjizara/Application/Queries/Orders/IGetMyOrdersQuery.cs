using Application.DTO;

namespace Application.Queries.Orders
{
    public interface IGetMyOrdersQuery : IQuery<PageSearch, PagedResponse<OrderDTO>> { }
}
