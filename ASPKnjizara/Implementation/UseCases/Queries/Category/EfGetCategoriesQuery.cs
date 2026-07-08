using Application.DTO;
using Application.Queries.Category;
using ASPKnjizara.DataAccess;

namespace Implementation.UseCases.Queries.Category
{
    public class EfGetCategoriesQuery : EfUseCase, IGetCategoriesQuery
    {
        public EfGetCategoriesQuery(ASPContext context)
            : base(context)
        {
        }

        public string Id => "get-categories";

        public string Name => "Get categories";

        public IEnumerable<CategoryDTO> Execute(KeywordSearchDTO request)
        {
            var query = _context.Categories.AsQueryable();

            if(!string.IsNullOrEmpty(request.Keyword))
            {
                query = query.Where(x => x.Name.Contains(request.Keyword));
            }

            return query.Select(x => new CategoryDTO
            {
                Id = x.Id,
                Name = x.Name,

            }).ToList();
        }
    }
}
