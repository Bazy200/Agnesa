using Application.DTO;
using Application.Extensions;
using Application.Queries.Author;
using ASPKnjizara.DataAccess;

namespace Implementation.UseCases.Queries.Author
{
    public class EfGetAuthorsQuery : EfUseCase, IGetAuthorsQuery
    {
        public EfGetAuthorsQuery(ASPContext context)
            : base(context)
        {
        }

        public string Id => "get-authors";

        public string Name => "Get authors";

        public PagedResponse<AuthorDTO> Execute(AuthorsSearchDTO request)
        {
            var query = _context.Authors.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Keyword))
                query = query.Where(x =>
                    x.FirstName.Contains(request.Keyword) ||
                    x.LastName.Contains(request.Keyword));

            return query
                .OrderBy(x => x.LastName)
                .Paginate(request, x => new AuthorDTO
                {
                    Id = x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Biography = x.Biography,
                    BirthYear = x.BirthYear,
                    DeathYear = x.DeathYear,
                    Nationality = x.Nationality,
                    Image = x.Image,
                    Books = new List<BookDTO>()
                });
        }
    }
}
