using Application.DTO;

namespace Application.Queries.Publisher
{
    public interface IGetPublishersQuery : IQuery<KeywordSearchDTO, IEnumerable<PublisherDTO>>
    {
    }
}
