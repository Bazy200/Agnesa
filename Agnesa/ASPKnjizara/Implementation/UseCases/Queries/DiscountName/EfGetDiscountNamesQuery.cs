using Application.DTO;
using Application.Queries.DiscountName;
using ASPKnjizara.DataAccess;

namespace Implementation.UseCases.Queries.DiscountName
{
    public class EfGetDiscountNamesQuery : EfUseCase, IGetDiscountNamesQuery
    {
        public EfGetDiscountNamesQuery(ASPContext context)
            : base(context)
        {
        }

        public string Id => "get-discount-names";

        public string Name => "Get-discount-names";

        public IEnumerable<DiscountNameDTO> Execute(KeywordSearchDTO request)
        {
            var query = _context.DiscountNames.AsQueryable();

            if(!string.IsNullOrEmpty(request.Keyword))
            {
                query = query.Where(x => x.Name.Contains(request.Keyword));
            }

            var data = query.Select(x => new DiscountNameDTO
            {
                Id = x.Id,
                Name = x.Name,
            }).ToList();

            return data;
        }
    }
}
