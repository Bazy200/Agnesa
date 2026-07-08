using Application.DTO;

namespace Application.Queries.DiscountName
{
    public interface IGetDiscountNamesQuery : IQuery<KeywordSearchDTO, IEnumerable<DiscountNameDTO>>
    {
    }
}
