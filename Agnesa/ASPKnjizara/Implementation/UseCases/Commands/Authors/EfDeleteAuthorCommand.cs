using Application.Commands.Authors;
using Application.Exceptions;
using ASPKnjizara.DataAccess;
using FluentValidation;
using Implementation.Validation;

namespace Implementation.UseCases.Commands.Authors
{
    public class EfDeleteAuthorCommand : EfUseCase, IDeleteAuthorCommand
    {
        private readonly DeleteAuthorValidation _validator;

        public EfDeleteAuthorCommand(ASPContext context, DeleteAuthorValidation validator) : base(context)
        {
            _validator = validator;
        }

        public string Id => "delete-author";

        public string Name => "Delete author";

        public void Execute(int data)
        {
            var author = _context.Authors.Find(data);

            if (author == null)
            {
                throw new EntityNotFoundException("Autor", data);
            }

            _validator.ValidateAndThrow(data);

            _context.Authors.Remove(author);
            _context.SaveChanges();
        }
    }
}
