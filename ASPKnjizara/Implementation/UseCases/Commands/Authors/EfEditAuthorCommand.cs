using Application.Commands.Authors;
using Application.DTO;
using Application.Exceptions;
using ASPKnjizara.DataAccess;
using FluentValidation;
using Implementation.Validation;

namespace Implementation.UseCases.Commands.Authors
{
    public class EfEditAuthorCommand : EfUseCase, IEditAuthorCommand
    {
        private readonly EditAuthorValidation _validator;

        public EfEditAuthorCommand(ASPContext context, EditAuthorValidation validator) : base(context)
        {
            _validator = validator;
        }

        public string Id => "edit-author";

        public string Name => "Edit author";

        public void Execute(EditAuthorDTO data)
        {
            var author = _context.Authors.Find(data.Id);

            if (author == null)
            {
                throw new EntityNotFoundException("Autor", data.Id);
            }

            _validator.ValidateAndThrow(data);

            author.FirstName = data.FirstName;
            author.LastName = data.LastName;
            author.Biography = data.Biography;
            author.BirthYear = data.BirthYear;
            author.DeathYear = data.DeathYear;
            author.Nationality = data.Nationality;
            author.Image = data.Image;

            _context.SaveChanges();
        }
    }
}
