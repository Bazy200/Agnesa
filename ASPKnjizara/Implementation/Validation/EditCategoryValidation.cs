using Application.DTO;
using ASPKnjizara.DataAccess;
using FluentValidation;

namespace Implementation.Validation
{
    public class EditCategoryValidation : AbstractValidator<CategoryDTO>
    {
        private readonly ASPContext _ctx;

        public EditCategoryValidation(ASPContext ctx)
        {
            _ctx = ctx;

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Polje je obavezno")
                .MaximumLength(100).WithMessage("Naziv ne sme biti duzi od 100 karaktera")
                .Must((dto, name) => IsCategoryNameUnique(dto, name))
                .WithMessage("Kategorija vec postoji");
        }

        private bool IsCategoryNameUnique(CategoryDTO dto, string name)
        {
            return !_ctx.Categories.Any(c => c.Name == name && c.Id != dto.Id);
        }
    }
}
