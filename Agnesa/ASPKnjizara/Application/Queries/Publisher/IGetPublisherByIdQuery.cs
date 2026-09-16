using Application.DTO;

namespace Application.Queries.Publisher
{
    public interface IGetPublisherByIdQuery : IQuery<int, EditPublisherDTO>
    {
    }
}
