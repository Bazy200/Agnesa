using Application.DTO;
using Application.Queries.Book;
using ASPKnjizara.DataAccess;

namespace Implementation.UseCases.Queries.Book
{
    public class EfGetBookRatingsQuery : EfUseCase, IGetBookRatingsQuery
    {
        public EfGetBookRatingsQuery(ASPContext context) : base(context) { }

        public string Id => "get-book-ratings";
        public string Name => "Get book ratings";

        public IEnumerable<RatingResponseDTO> Execute(int request)
        {
            return _context.Ratings
                .Where(x => x.BookId == request)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new RatingResponseDTO
                {
                    Id = x.Id,
                    UserName = x.User.FirstName + " " + x.User.LastName,
                    Value = x.Value,
                    Comment = x.Comment,
                    CreatedAt = x.CreatedAt
                })
                .ToList();
        }
    }
}
