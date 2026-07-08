using Application.DTO;
using Application.Queries.Publisher;
using ASPKnjizara.DataAccess;

namespace Implementation.UseCases.Queries.Publisher
{
    public class EfGetPublishersQuery : EfUseCase, IGetPublishersQuery
    {
        public EfGetPublishersQuery(ASPContext context)
            : base(context)
        {
        }

        public string Id => "search-publishers";

        public string Name => "Search publishers";

        public IEnumerable<PublisherDTO> Execute(KeywordSearchDTO request)
        {
            var query = _context.Publishers.AsQueryable();

            if (!string.IsNullOrEmpty(request.Keyword))
            {
                query = query.Where(x => x.Name.Contains(request.Keyword));
            }

            var data = query.Select(x => new PublisherDTO
            {
                Id = x.Id,
                Name = x.Name,
                Books = x.Books.Select(b => b.Name)
            }).ToList();

            return data;
        }
    }
}
