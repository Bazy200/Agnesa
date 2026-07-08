using ASPKnjizara.DataAccess;
using FluentValidation;

namespace Implementation.Validation
{
    public class DeletePublisherValidation : AbstractValidator<int>
    {
        private readonly ASPContext _ctx;

        public DeletePublisherValidation(ASPContext ctx)
        {
            _ctx = ctx;

            RuleFor(id => id)
                .Must(PublisherHasNoBooks)
                .WithMessage("Nije moguce obrisati izdavaca koji ima knjige.");
        }

        private bool PublisherHasNoBooks(int id)
        {
            return !_ctx.Publishers.Any(x => x.Id == id && x.Books.Any());
        }
    }
}
