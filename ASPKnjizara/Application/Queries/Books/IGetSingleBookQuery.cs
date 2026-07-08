using Application.DTO;

namespace Application.Queries.Book
{
    public interface IGetSingleBookQuery : IQuery<int, BookDetailDTO>
    {
    }
}
