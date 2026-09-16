using Application.DTO;
using Application.Queries.City;
using ASPKnjizara.DataAccess;

namespace Implementation.UseCases.Queries.City
{
    public class EfGetCitiesQuery : EfUseCase, IGetCitiesQuery
    {
        public EfGetCitiesQuery(ASPContext context) : base(context)
        {
        }

        public string Id => "search-cities";

        public string Name => "Search cities";

        public IEnumerable<CityDTO> Execute(KeywordSearchDTO request)
        {
            var data = _context.Cities.Select(x => new CityDTO
            {
                Id = x.Id,
                Name = x.Name,
            }).ToList();

            return data;
        }
    }
}
