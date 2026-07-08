using Application.DTO;

namespace Application.Queries.Author
{
    public interface IGetAuthorsQuery : IQuery<AuthorsSearchDTO, PagedResponse<AuthorDTO>>
    {
    }
}
