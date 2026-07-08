using Application.DTO;

namespace Application.Queries.Book
{
    public interface IGetBookRatingsQuery : IQuery<int, IEnumerable<RatingResponseDTO>>
    {
    }
}
