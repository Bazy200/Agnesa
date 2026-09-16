using Application.DTO;
using ASPKnjizara.DataAccess;
using FluentValidation;
using System;

namespace Implementation.Validation
{
    public class EditBookValidation : AbstractValidator<EditBookDTO>
    {
        private const string required = "Ovo je obavezno polje";
        private readonly ASPContext _ctx;

        public EditBookValidation(ASPContext ctx)
        {
            _ctx = ctx;

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(required)
                .MinimumLength(2).WithMessage("Naziv knjige mora imati bar 2 karaktera")
                .MaximumLength(150).WithMessage("Naziv knjige ne sme biti duzi od 150 karaktera");

            RuleFor(x => x.ArticleCode)
                .NotEmpty().WithMessage(required)
                .Must((dto, code) => IsArticleCodeUnique(dto, code))
                .WithMessage("Sifra artikla je vec u upotrebi");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage(required)
                .MinimumLength(10).WithMessage("Opis mora imati bar 10 karaktera");

            RuleFor(x => x.Isbn)
                .NotEmpty().WithMessage(required)
                .Must(x => x != null && (x.Length == 10 || x.Length == 13)).WithMessage("ISBN mora imati 10 ili 13 karaktera")
                .Must((dto, isbn) => IsIsbnUnique(dto, isbn))
                .WithMessage("ISBN je vec u upotrebi");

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

        private bool IsArticleCodeUnique(EditBookDTO dto, string code)
        {
            return !_ctx.Books.Any(b => b.ArticleCode == code && b.Id != dto.Id && b.DeletedAt == null);
        }

        private bool IsIsbnUnique(EditBookDTO dto, string isbn)
        {
            return !_ctx.Books.Any(b => b.Isbn == isbn && b.Id != dto.Id && b.DeletedAt == null);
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
