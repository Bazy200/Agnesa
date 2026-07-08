using Application.DTO;

namespace Application.Queries.Status
{
    public interface IGetStatusQuery : IQuery<KeywordSearchDTO, IEnumerable<StatusDTO>>
    {
    }
}
