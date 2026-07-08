using Application.DTO;

namespace Application.Queries.Cart
{
    public interface IGetCartQuery : IQuery<int, IEnumerable<CartItemDTO>>
    {
    }
}
