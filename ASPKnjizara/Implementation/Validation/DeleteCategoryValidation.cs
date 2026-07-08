using ASPKnjizara.DataAccess;
using FluentValidation;

namespace Implementation.Validation
{
    public class DeleteCategoryValidation : AbstractValidator<int>
    {
        private readonly ASPContext _ctx;

        public DeleteCategoryValidation(ASPContext ctx)
        {
            _ctx = ctx;

            RuleFor(id => id)
                .Must(CategoryHasNoBooks)
                .WithMessage("Nije moguce obrisati kategoriju koja ima knjige.");

            RuleFor(id => id)
                .Must(CategoryHasNoChildren)
                .WithMessage("Nije moguce obrisati kategoriju koja ima potkategorije.");
        }

        private bool CategoryHasNoBooks(int id)
        {
            return !_ctx.Categories.Any(x => x.Id == id && x.Books.Any());
        }

        private bool CategoryHasNoChildren(int id)
        {
            return !_ctx.Categories.Any(x => x.Id == id && x.Children.Any());
        }
    }
}
