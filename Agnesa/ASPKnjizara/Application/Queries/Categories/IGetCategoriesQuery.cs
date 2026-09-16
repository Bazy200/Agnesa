using Application.DTO;

namespace Application.Queries.Category
{
    public interface IGetCategoriesQuery : IQuery<KeywordSearchDTO, IEnumerable<CategoryDTO>>
    {
    }
}
