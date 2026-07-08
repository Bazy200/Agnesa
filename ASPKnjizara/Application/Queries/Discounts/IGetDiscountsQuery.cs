using Application.DTO;

namespace Application.Queries.Discount
{
    public interface IGetDiscountsQuery : IQuery<DiscountSearchDTO, PagedResponse<DiscountDTO>>
    {
    }
}
