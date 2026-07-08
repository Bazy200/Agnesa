using Application.Commands.Authors;
using Application.DTO;
using ASPKnjizara.DataAccess;
using Domain;
using FluentValidation;
using Implementation.Validation;

namespace Implementation.UseCases.Commands.Authors
{
    public class EfCreateAuthorCommand : EfUseCase, ICreateAuthorCommand
    {
        private readonly AuthorValidation _validator;

        public EfCreateAuthorCommand(ASPContext context, AuthorValidation validator) : base(context)
        {
            _validator = validator;
        }

        public string Id => "create-author";

        public string Name => "Create author";

        public void Execute(CreateAuthorDTO data)
        {
            _validator.ValidateAndThrow(data);

            var author = new Autor
            {
                FirstName = data.FirstName,
                LastName = data.LastName,
                Biography = data.Biography,
                BirthYear = data.BirthYear,
                DeathYear = data.DeathYear,
                Nationality = data.Nationality,
                Image = data.Image
            };

            _context.Authors.Add(author);
            _context.SaveChanges();
        }
    }
}
