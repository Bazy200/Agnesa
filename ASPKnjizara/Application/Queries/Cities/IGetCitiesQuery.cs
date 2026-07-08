using Application.DTO;

namespace Application.Queries.City
{
    public interface IGetCitiesQuery : IQuery<KeywordSearchDTO, IEnumerable<CityDTO>>
    {
    }
}
