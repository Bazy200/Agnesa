using Application.DTO;
using Application.Exceptions;
using Application.Queries.Publisher;
using ASPKnjizara.DataAccess;

namespace Implementation.UseCases.Queries.Publisher
{
    public class EfGetPublisherByIdQuery : EfUseCase, IGetPublisherByIdQuery
    {
        public EfGetPublisherByIdQuery(ASPContext context) : base(context)
        {
        }

        public string Id => "get-publisher-by-id";

        public string Name => "Get publisher by id";

        public EditPublisherDTO Execute(int data)
        {
            var publisher = _context.Publishers.Find(data);

            if (publisher == null)
            {
                throw new EntityNotFoundException("Publisher", data);
            }

            return new EditPublisherDTO
            {
                Id = publisher.Id,
                Name = publisher.Name,
            };
        }
    }
}
