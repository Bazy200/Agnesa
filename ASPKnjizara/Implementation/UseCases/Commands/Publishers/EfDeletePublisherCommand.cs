using Application.Commands.Publishers;
using Application.Exceptions;
using ASPKnjizara.DataAccess;
using FluentValidation;
using Implementation.Validation;

namespace Implementation.UseCases.Commands.Publishers
{
    public class EfDeletePublisherCommand : EfUseCase, IDeletePublisherCommand
    {
        private readonly DeletePublisherValidation _validator;

        public EfDeletePublisherCommand(ASPContext context, DeletePublisherValidation validator) : base(context)
        {
            _validator = validator;
        }

        public string Id => "delete-publisher";

        public string Name => "Delete publisher";

        public void Execute(int data)
        {
            var publisher = _context.Publishers.Find(data);

            if (publisher == null)
            {
                throw new EntityNotFoundException("Publisher", data);
            }

            _validator.ValidateAndThrow(data);

            _context.Publishers.Remove(publisher);
            _context.SaveChanges();
        }
    }
}
