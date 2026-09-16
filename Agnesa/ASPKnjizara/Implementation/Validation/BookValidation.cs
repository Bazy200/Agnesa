using Application.DTO;
using ASPKnjizara.DataAccess;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Implementation.Validation
{
    public class BookValidation : AbstractValidator<BookInputDTO>
    {
        private const string required = "Ovo je obavezno polje";
        private readonly ASPContext _ctx;

        public BookValidation(ASPContext ctx)
        {
            _ctx = ctx;

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(required)
                .MinimumLength(2).WithMessage("Naziv knjige mora imati bar 2 karaktera")
                .MaximumLength(150).WithMessage("Naziv knjige ne sme biti duzi od 150 karaktera");

            RuleFor(x => x.ArticleCode)
                .NotEmpty().WithMessage(required)
                .Must(IsArticleCodeUnique).WithMessage("Sifra artikla je vec u upotrebi");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage(required)
                .MinimumLength(10).WithMessage("Opis mora imati bar 10 karaktera");

            RuleFor(x => x.Isbn)
                .NotEmpty().WithMessage(required)
                .Must(x => x != null && x.Length >= 10 && x.Length <= 13).WithMessage("ISBN mora imati između 10 i 13 karaktera")
                .Must(IsIsbnUnique).WithMessage("ISBN je vec u upotrebi");

            RuleFor(x => x.NumberOfPages)
                .GreaterThan(0).WithMessage("Broj strana mora biti veci od 0");

            RuleFor(x => x.PublicationYear)
                .GreaterThan(1000).WithMessage("Godina izdavanja nije ispravna")
                .LessThanOrEqualTo(DateTime.Now.Year).WithMessage("Godina izdavanja ne moze biti u buducnosti");

            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage(required)
                .Must(CategoryExists).WithMessage("Izabrana kategorija ne postoji");

            RuleFor(x => x.PublisherId)
                .NotEmpty().WithMessage(required)
                .Must(PublisherExists).WithMessage("Izabrani izdavac ne postoji");

            RuleFor(x => x.AuthorId)
                .NotEmpty().WithMessage(required)
                .Must(AuthorExists).WithMessage("Izabrani autor ne postoji");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Cena mora biti veca od 0");

            RuleFor(x => x.Quantity)
                .GreaterThanOrEqualTo(0).WithMessage("Kolicina ne moze biti negativna");
        }

        private bool IsArticleCodeUnique(string code)
        {
            return !_ctx.Books.Any(b => b.ArticleCode == code && b.DeletedAt == null);
        }

        private bool IsIsbnUnique(string isbn)
        {
            return !_ctx.Books.Any(b => b.Isbn == isbn && b.DeletedAt == null);
        }

        private bool CategoryExists(int id)
        {
            return _ctx.Categories.Any(c => c.Id == id);
        }

        private bool PublisherExists(int id)
        {
            return _ctx.Publishers.Any(p => p.Id == id);
        }

        private bool AuthorExists(int id)
        {
            return _ctx.Authors.Any(a => a.Id == id);
        }
    }
}
