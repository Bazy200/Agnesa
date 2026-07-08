using Application.Commands.Publishers;
using Application.DTO;
using Application.Exceptions;
using ASPKnjizara.DataAccess;
using FluentValidation;
using Implementation.Validation;

namespace Implementation.UseCases.Commands.Publishers
{
    public class EfEditPublisherCommand : EfUseCase, IEditPublisherCommand
    {
        private readonly EditPublisherValidation _validator;

        public EfEditPublisherCommand(ASPContext context, EditPublisherValidation validator) : base(context)
        {
            _validator = validator;
        }

        public string Id => "edit-publisher";

        public string Name => "Edit publisher";

        public void Execute(EditPublisherDTO data)
        {
            var publisher = _context.Publishers.Find(data.Id);

            if (publisher == null)
            {
                throw new EntityNotFoundException("Publisher", data.Id);
            }

            _validator.ValidateAndThrow(data);

            publisher.Name = data.Name;

            _context.SaveChanges();
        }
    }
}
