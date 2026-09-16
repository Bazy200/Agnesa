using Application.DTO;

namespace Application.Queries.Category
{
    public interface IGetCategoryByIdQuery : IQuery<int, CategoryDTO>
    {
    }
}
