using ASPKnjizara.DataAccess;
using FluentValidation;

namespace Implementation.Validation
{
    public class DeleteAuthorValidation : AbstractValidator<int>
    {
        private readonly ASPContext _ctx;

        public DeleteAuthorValidation(ASPContext ctx)
        {
            _ctx = ctx;

            RuleFor(id => id)
                .Must(AuthorHasNoBooks)
                .WithMessage("Nije moguce obrisati autora koji ima knjige.");
        }

        private bool AuthorHasNoBooks(int id)
        {
            return !_ctx.Authors.Any(x => x.Id == id && x.Books.Any());
        }
    }
}
