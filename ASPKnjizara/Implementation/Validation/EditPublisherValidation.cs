using Application.DTO;
using ASPKnjizara.DataAccess;
using FluentValidation;

namespace Implementation.Validation
{
    public class EditPublisherValidation : AbstractValidator<EditPublisherDTO>
    {
        private readonly ASPContext _ctx;

        public EditPublisherValidation(ASPContext ctx)
        {
            _ctx = ctx;

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Polje je obavezno")
                .MinimumLength(2).WithMessage("Naziv izdavaca mora imati bar 2 karaktera")
                .MaximumLength(100).WithMessage("Naziv ne sme biti duzi od 100 karaktera")
                .Must((dto, name) => IsPublisherNameUnique(dto, name))
                .WithMessage("Izdavac vec postoji");
        }

        private bool IsPublisherNameUnique(EditPublisherDTO dto, string name)
        {
            return !_ctx.Publishers.Any(p => p.Name == name && p.Id != dto.Id);
        }
    }
}
