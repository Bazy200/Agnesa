using Application.DTO;
using ASPKnjizara.DataAccess;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Implementation.Validation
{
    public class PublisherValidation : AbstractValidator<CreatePublisherDTO>
    {
        private readonly ASPContext _ctx;

        public PublisherValidation(ASPContext ctx)
        {
            _ctx = ctx;

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Polje je obavezno")
                .MinimumLength(2).WithMessage("Naziv izdavaca mora imati bar 2 karaktera")
                .MaximumLength(100).WithMessage("Naziv ne sme biti duzi od 100 karaktera")
                .Must(IsPublisherNameUnique).WithMessage("Izdavac vec postoji");
        }

        private bool IsPublisherNameUnique(string name)
        {
            return !_ctx.Publishers.Any(p => p.Name == name);
        }
    }
}
