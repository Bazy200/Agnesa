using Application.DTO;
using ASPKnjizara.DataAccess;
using FluentValidation;

namespace Implementation.Validation
{
    public class RatingValidation : AbstractValidator<RatingDTO>
    {
        private readonly ASPContext _ctx;
        private readonly int _userId;

        public RatingValidation(ASPContext ctx, int userId)
        {
            _ctx = ctx;
            _userId = userId;

            RuleFor(x => x.Value)
                .InclusiveBetween(1, 5).WithMessage("Ocena mora biti izmedju 1 i 5");

            RuleFor(x => x.Comment)
                .MaximumLength(500).WithMessage("Komentar ne sme biti duzi od 500 karaktera")
                .When(x => x.Comment != null);

            RuleFor(x => x.BookId)
                .Must(UserBoughtBook)
                .WithMessage("Mozete oceniti samo knjige koje ste kupili");

            RuleFor(x => x.BookId)
                .Must(HasNotRatedBook)
                .WithMessage("Vec ste ocenili ovu knjigu");
        }

        private bool UserBoughtBook(int bookId)
        {
            return _ctx.OrderItems.Any(oi => oi.BookId == bookId && oi.Order.UserId == _userId);
        }

        private bool HasNotRatedBook(int bookId)
        {
            return !_ctx.Ratings.Any(r => r.BookId == bookId && r.UserId == _userId);
        }
    }
}
