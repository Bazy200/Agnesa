using Application.DTO;
using ASPKnjizara.DataAccess;
using FluentValidation;

namespace Implementation.Validation
{
    public class AuthorValidation : AbstractValidator<CreateAuthorDTO>
    {
        private const string required = "Ovo je obavezno polje";

        public AuthorValidation(ASPContext ctx)
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage(required)
                .MaximumLength(100).WithMessage("Ime ne sme biti duze od 100 karaktera");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage(required)
                .MaximumLength(100).WithMessage("Prezime ne sme biti duze od 100 karaktera");

            RuleFor(x => x.Biography)
                .NotEmpty().WithMessage(required)
                .MinimumLength(10).WithMessage("Biografija mora imati bar 10 karaktera");

            RuleFor(x => x.BirthYear)
                .GreaterThan(0).WithMessage("Godina rodjenja nije ispravna")
                .LessThan(DateTime.Now.Year).WithMessage("Godina rodjenja ne moze biti u buducnosti");

            RuleFor(x => x.DeathYear)
                .GreaterThan(x => x.BirthYear).WithMessage("Godina smrti mora biti posle godine rodjenja")
                .LessThanOrEqualTo(DateTime.Now.Year).WithMessage("Godina smrti ne moze biti u buducnosti")
                .When(x => x.DeathYear.HasValue);

            RuleFor(x => x.Nationality)
                .MaximumLength(100).WithMessage("Nacionalnost ne sme biti duza od 100 karaktera")
                .When(x => !string.IsNullOrEmpty(x.Nationality));
        }
    }
}
