using Application.DTO;
using Application.Exceptions;
using Application.Queries.Category;
using ASPKnjizara.DataAccess;

namespace Implementation.UseCases.Queries.Category
{
    public class EfGetCategoryByIdQuery : EfUseCase, IGetCategoryByIdQuery
    {
        public EfGetCategoryByIdQuery(ASPContext context) : base(context)
        {
        }

        public string Id => "get-category-by-id";

        public string Name => "Get category by id";

        public CategoryDTO Execute(int data)
        {
            var category = _context.Categories.Find(data);

            if (category == null)
            {
                throw new EntityNotFoundException("Category", data);
            }

            return new CategoryDTO
            {
                Id = category.Id,
                Name = category.Name,
            };
        }
    }
}
