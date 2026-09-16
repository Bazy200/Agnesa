using Application.DTO;

namespace Application.Queries.Discount
{
    public interface IGetDiscountByIdQuery : IQuery<int, EditDiscountDTO>
    {
    }
}
