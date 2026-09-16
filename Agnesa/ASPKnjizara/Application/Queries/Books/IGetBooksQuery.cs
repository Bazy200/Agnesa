using Application.DTO;

namespace Application.Queries.Book
{
    public interface IGetBooksQuery : IQuery<BookSearchDTO, PagedResponse<BookDTO>>
    {
    }
}
