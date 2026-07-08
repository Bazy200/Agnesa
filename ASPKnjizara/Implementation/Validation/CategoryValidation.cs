using Application.DTO;
using ASPKnjizara.DataAccess;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Implementation.Validation
{
    public class CategoryValidation : AbstractValidator<CategoryDTO>
    {
        private readonly ASPContext _ctx;

        public CategoryValidation(ASPContext ctx)
        {
            _ctx = ctx;

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Polje je obavezno")
                .MaximumLength(100).WithMessage("Naziv ne sme biti duzi od 100 karaktera")
                .Must(IsCategoryNameUnique).WithMessage("Kategorija vec postoji");
        }

        private bool IsCategoryNameUnique(string name)
        {
            return !_ctx.Categories.Any(c => c.Name == name);
        }
    }
}
