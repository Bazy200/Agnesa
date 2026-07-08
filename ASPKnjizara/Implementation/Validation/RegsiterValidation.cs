using Application.DTO;
using ASPKnjizara.DataAccess;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Implementation.Validation
{
    public class RegsiterValidation : AbstractValidator<RegisterUserDTO>
    {
        private const string required = "Ovo je obavezno polje";
        private readonly ASPContext _ctx;

        public RegsiterValidation(ASPContext ctx)
        {
            _ctx = ctx;

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(required)
                .EmailAddress().WithMessage("Pogresan format email-a")
                .Must(IsEmailUnique).WithMessage("Email je vec u upotrebi");

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage(required)
                .MinimumLength(3).WithMessage("Ime treba da ima makar 3 slova");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage(required)
                .MinimumLength(3).WithMessage("Prezime treba da ima makar 3 slova");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage(required)
                .Matches(@"^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[\W_]).{8,}$")
                .WithMessage("Sifra mora da ima bar 8 karktera da ima bar jedno veliko slovo, jedno malo, jedan broji jedan specijalni karakter");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage(required)
                .Matches(@"^06\d+$").WithMessage("Broj telefona mora da pocinje sa 06 i da sadrzi samo cifre")
                .MaximumLength(16).WithMessage("Broj telefona moze imati maksimalno 16 karaktera");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage(required);

            RuleFor(x => x.CityId)
                .NotEmpty().WithMessage(required)
                .Must(CityExists).WithMessage("Grad ne postoji");
        }

        private bool IsEmailUnique(string email)
        {
            return !_ctx.Users.Any(u => u.Email == email && u.DeletedAt == null);
        }

        private bool CityExists(int cityId)
        {
            return _ctx.Cities.Any(c => c.Id == cityId);
        }
    }
}
