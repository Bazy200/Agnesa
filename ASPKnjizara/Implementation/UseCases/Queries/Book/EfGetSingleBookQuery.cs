using Application;
using Application.DTO;
using Application.Exceptions;
using Application.Queries.Book;
using ASPKnjizara.DataAccess;

namespace Implementation.UseCases.Queries.Book
{
    public class EfGetSingleBookQuery : EfUseCase, IGetSingleBookQuery
    {
        private readonly IApplicationUser _user;

        public EfGetSingleBookQuery(ASPContext context, IApplicationUser user)
            : base(context)
        {
            _user = user;
        }

        public string Id => "get-book";

        public string Name => "Get book";

        public BookDetailDTO Execute(int request)
        {
            var book = _context.Books.Find(request);

            if (book == null) throw new EntityNotFoundException("Book", request);

            return new BookDetailDTO
            {
                Id = book.Id,
                BookName = book.Name,
                Description = book.Description,
                ArticleCode = book.ArticleCode,
                Isbn = book.Isbn,
                Author = book.Author.FirstName + " " + book.Author.LastName,
                AuthorId = book.AuthorId,
                Category = book.Category.Name,
                CategoryId = book.CategoryId,
                NumberOfPages = book.NumberOfPages,
                PublicationYear = book.PublicationYear,
                Publisher = book.Publisher.Name,
                PublisherId = book.PublisherId,
                Quantity = book.Quantity,
                Image = book.Image,
                Rating = book.Ratings.Average(x => (double?)x.Value),
                Discount = book.Discounts.OrderByDescending(x => x.DateFrom)
                                         .Select(x => (double?)x.Percentage)
                                         .FirstOrDefault(),
                DiscountName = book.Discounts.OrderByDescending(x => x.DateFrom)
                                             .Select(x => x.DiscountName.Name)
                                             .FirstOrDefault(),
                DiscountDateTo = book.Discounts.OrderByDescending(x => x.DateFrom)
                                               .Select(x => (DateTime?)x.DateTo)
                                               .FirstOrDefault(),
                Price = book.Prices.OrderByDescending(x => x.Date)
                                .Select(x => x.Amount)  
                                .FirstOrDefault(),
                UserBoughtBook = _context.OrderItems.Any(x => x.BookId == request && x.Order.UserId == _user.Id),
                UserHasRated = _context.Ratings.Any(x => x.BookId == request && x.UserId == _user.Id),
            };
        }
    }
}
