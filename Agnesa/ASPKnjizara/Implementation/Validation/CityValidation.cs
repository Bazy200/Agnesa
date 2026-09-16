using Application.DTO;
using ASPKnjizara.DataAccess;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Implementation.Validation
{
    public class CityValidation : AbstractValidator<CityDTO>
    {
        private readonly ASPContext _ctx;

        public CityValidation(ASPContext ctx)
        {
            _ctx = ctx;

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Polje je obavezno")
                .MinimumLength(2).WithMessage("Naziv grada mora imati bar 2 karaktera")
                .MaximumLength(100).WithMessage("Naziv ne sme biti duzi od 100 karaktera")
                .Must(IsCityNameUnique).WithMessage("Grad vec postoji");
        }

        private bool IsCityNameUnique(string name)
        {
            return !_ctx.Cities.Any(c => c.Name == name);
        }
    }
}
