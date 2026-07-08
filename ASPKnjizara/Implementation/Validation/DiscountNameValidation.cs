using Application.DTO;
using ASPKnjizara.DataAccess;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Implementation.Validation
{
    public class DiscountNameValidation : AbstractValidator<DiscountNameDTO>
    {
        private readonly ASPContext _ctx;

        public DiscountNameValidation(ASPContext ctx)
        {
            _ctx = ctx;

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Polje je obavezno")
                .MinimumLength(3).WithMessage("Naziv popusta mora imati bar 3 karaktera")
                .MaximumLength(100).WithMessage("Naziv ne sme biti duzi od 100 karaktera")
                .Must(IsDiscountNameUnique).WithMessage("Naziv popusta vec postoji");
        }

        private bool IsDiscountNameUnique(string name)
        {
            return !_ctx.DiscountNames.Any(d => d.Name == name);
        }
    }
}
