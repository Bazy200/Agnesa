using Application.DTO;
using ASPKnjizara.DataAccess;
using FluentValidation;

namespace Implementation.Validation
{
    public class DiscountValidation : AbstractValidator<CreateDiscountDTO>
    {
        private const string required = "Ovo je obavezno polje";
        private readonly ASPContext _ctx;

        public DiscountValidation(ASPContext ctx)
        {
            _ctx = ctx;

            RuleFor(x => x.BookId)
                .NotEmpty().WithMessage(required)
                .Must(id => ctx.Books.Any(x => x.Id == id && x.DeletedAt == null))
                .WithMessage("Izabrana knjiga ne postoji");

            RuleFor(x => x.DiscountNameId)
                .NotEmpty().WithMessage(required)
                .Must(id => ctx.DiscountNames.Any(x => x.Id == id))
                .WithMessage("Izabrani naziv popusta ne postoji");

            RuleFor(x => x.Percentage)
                .Must(p => p >= 1 && p <= 100)
                .WithMessage("Popust mora biti izmedju 1 i 100 procenata");

            RuleFor(x => x.DateFrom)
                .NotEmpty().WithMessage(required)
                .Must(d => d.Date >= DateTime.Today)
                .WithMessage("Datum pocetka ne moze biti u proslosti");

            RuleFor(x => x.DateTo)
                .NotEmpty().WithMessage(required)
                .Must((dto, dateTo) => dateTo > dto.DateFrom)
                .WithMessage("Datum kraja mora biti posle datuma pocetka");

            RuleFor(x => x.DateFrom)
                .Must((dto, _) => !HasOverlappingDiscount(dto))
                .WithMessage("Knjiga vec ima popust u zadatom periodu");
        }

        private bool HasOverlappingDiscount(CreateDiscountDTO dto)
        {
            return _ctx.Discounts.Any(x =>
                x.BookId == dto.BookId &&
                x.DateFrom < dto.DateTo &&
                x.DateTo > dto.DateFrom);
        }
    }
}
