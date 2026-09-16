using Application;
using Application.Commands.Ratings;
using Application.DTO;
using ASPKnjizara.DataAccess;
using Domain;
using FluentValidation;
using Implementation.Validation;

namespace Implementation.UseCases.Commands.Ratings
{
    public class EfCreateRatingCommand : EfUseCase, ICreateRatingCommand
    {
        private readonly IApplicationUser _user;

        public EfCreateRatingCommand(ASPContext context, IApplicationUser user) : base(context)
        {
            _user = user;
        }

        public string Id => "create-rating";

        public string Name => "Create rating";

        public void Execute(RatingDTO data)
        {
            var validator = new RatingValidation(_context, _user.Id);
            validator.ValidateAndThrow(data);

            var rating = new Rating
            {
                BookId = data.BookId,
                UserId = _user.Id,
                Value = data.Value,
                Comment = data.Comment,
                CreatedAt = DateTime.UtcNow
            };

            _context.Ratings.Add(rating);
            _context.SaveChanges();
        }
    }
}
