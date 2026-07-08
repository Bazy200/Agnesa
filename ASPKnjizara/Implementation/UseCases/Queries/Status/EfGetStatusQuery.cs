using Application.DTO;
using Application.Queries.Status;
using ASPKnjizara.DataAccess;

namespace Implementation.UseCases.Queries.Status
{
    public class EfGetStatusQuery : EfUseCase, IGetStatusQuery
    {
        public EfGetStatusQuery(ASPContext context)
            : base(context)
        {
        }

        public string Id => "get-statuses";

        public string Name => "get-statuses";

        public IEnumerable<StatusDTO> Execute(KeywordSearchDTO request)
        {
            var query = _context.Statuses.AsQueryable();

            if (!string.IsNullOrEmpty(request.Keyword))
            {
                query = query.Where(x => x.Name.Contains(request.Keyword));
            }

            var data = query.Select(x => new StatusDTO
            {
                Id = x.Id,
                Name = x.Name
            }).ToList();

            return data;
        }
    }
}
