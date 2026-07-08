using Application.DTO;
using ASPKnjizara.DataAccess;
using FluentValidation;

namespace Implementation.Validation
{
    public class EditDiscountValidation : AbstractValidator<EditDiscountDTO>
    {
        private const string required = "Ovo je obavezno polje";
        private readonly ASPContext _ctx;

        public EditDiscountValidation(ASPContext ctx)
        {
            _ctx = ctx;

            RuleFor(x => x.BookId)
                .NotEmpty().WithMessage(required)
                .Must(BookExists)
                .WithMessage("Izabrana knjiga ne postoji");

            RuleFor(x => x.DiscountNameId)
                .NotEmpty().WithMessage(required)
                .Must(DiscountNameExists)
                .WithMessage("Izabrani naziv popusta ne postoji");

            RuleFor(x => x.Percentage)
                .Must(p => p >= 1 && p <= 100)
                .WithMessage("Popust mora biti izmedju 1 i 100 procenata");

            RuleFor(x => x.DateFrom)
                .NotEmpty().WithMessage(required);

            RuleFor(x => x.DateTo)
                .NotEmpty().WithMessage(required)
                .Must((dto, dateTo) => dateTo > dto.DateFrom)
                .WithMessage("Datum kraja mora biti posle datuma pocetka");

            RuleFor(x => x.DateFrom)
                .Must((dto, _) => HasNoOverlappingDiscount(dto))
                .WithMessage("Knjiga vec ima popust u zadatom periodu");
        }

        private bool BookExists(int id)
        {
            return _ctx.Books.Any(x => x.Id == id && x.DeletedAt == null);
        }

        private bool DiscountNameExists(int id)
        {
            return _ctx.DiscountNames.Any(x => x.Id == id);
        }

        private bool HasNoOverlappingDiscount(EditDiscountDTO dto)
        {
            return !_ctx.Discounts.Any(x =>
                x.Id != dto.Id &&
                x.BookId == dto.BookId &&
                x.DateFrom < dto.DateTo &&
                x.DateTo > dto.DateFrom);
        }
    }
}
