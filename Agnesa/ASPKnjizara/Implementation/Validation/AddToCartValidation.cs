using Application.DTO;
using ASPKnjizara.DataAccess;
using FluentValidation;

namespace Implementation.Validation
{
    public class AddToCartValidation : AbstractValidator<AddToCartDTO>
    {
        private readonly ASPContext _ctx;

        public AddToCartValidation(ASPContext ctx)
        {
            _ctx = ctx;

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Količina mora biti veća od 0");

            RuleFor(x => x.BookId)
                .Must(BookExists)
                .WithMessage("Knjiga ne postoji");

            RuleFor(x => x.Quantity)
                .Must((dto, qty) => HasSufficientStock(dto.BookId, qty))
                .WithMessage("Nema dovoljno primeraka na stanju");
        }

        private bool BookExists(int bookId)
        {
            return _ctx.Books.Any(b => b.Id == bookId && b.DeletedAt == null);
        }

        private bool HasSufficientStock(int bookId, int quantity)
        {
            return _ctx.Books.Any(b => b.Id == bookId && b.DeletedAt == null && b.Quantity >= quantity);
        }
    }
}
