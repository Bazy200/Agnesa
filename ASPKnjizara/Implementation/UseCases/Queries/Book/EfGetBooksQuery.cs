using Application.DTO;
using Application.Extensions;
using Application.Queries.Book;
using ASPKnjizara.DataAccess;

namespace Implementation.UseCases.Queries.Book
{
    public class EfGetBooksQuery : EfUseCase, IGetBooksQuery
    {
        public EfGetBooksQuery(ASPContext context)
            : base(context)
        {
        }

        public string Id => "search-books";

        public string Name => "Search books";

        public PagedResponse<BookDTO> Execute(BookSearchDTO request)
        {
            var query = _context.Books.Where(x => x.DeletedAt == null);

            

            if(!string.IsNullOrEmpty(request.Publisher))
            {
                query = query.Where(x => x.Publisher.Name == request.Publisher);
            }

            if(!string.IsNullOrEmpty(request.Category))
            {
                query = query.Where(x => x.Category.Name == request.Category);
            }

            if(!string.IsNullOrEmpty(request.Keyword))
            {
                query = query.Where(x => x.Name.ToLower().Contains(request.Keyword.ToLower())
                || x.Author.FirstName.ToLower().Contains(request.Keyword.ToLower())
                || x.Author.LastName.ToLower().Contains(request.Keyword.ToLower())
                || x.Isbn.Contains(request.Keyword.ToLower())
                || x.Description.ToLower().Contains(request.Keyword.ToLower())
                || x.ArticleCode.ToLower().Contains(request.Keyword.ToLower()));
            }

            if(request.Price_from.HasValue)
            {
                query = query.Where(x => x.Prices.OrderByDescending(p => p.Date)
                                                  .Select(p => p.Amount)
                                                  .FirstOrDefault() >= request.Price_from.Value);
            }

            if(request.Price_to.HasValue)
            {
                query = query.Where(x => x.Prices.OrderByDescending(x => x.Date)
                                                  .Select(x => x.Amount)
                                                  .FirstOrDefault() <= request.Price_to.Value);
            }

            if(request.Rating.HasValue)
            {
                query = query.Where(x => x.Ratings.Any()
                    && x.Ratings.Average(r => r.Value) >= request.Rating.Value);
            }

            if(request.isDiscounted.HasValue && request.isDiscounted.Value)
            {
                var now = DateTime.UtcNow;
                query = query.Where(x => x.Discounts.Any(d => d.DateFrom <= now && d.DateTo >= now));
            }

            if(!string.IsNullOrEmpty(request.SortBy))
            {
                if(request.SortBy == "price_asc")
                    query = query.OrderBy(x => x.Prices.OrderByDescending(p => p.Date).Select(p => p.Amount).FirstOrDefault());
                else if(request.SortBy == "price_desc")
                    query = query.OrderByDescending(x => x.Prices.OrderByDescending(p => p.Date).Select(p => p.Amount).FirstOrDefault());
                else if(request.SortBy == "name_asc")
                    query = query.OrderBy(x => x.Name);
                else if(request.SortBy == "name_desc")
                    query = query.OrderByDescending(x => x.Name);
                else if(request.SortBy == "rating")
                    query = query.OrderByDescending(x => x.Ratings.Average(r => (double?)r.Value));
                else if(request.SortBy == "publicationYear")
                    query = query.OrderByDescending(x => x.PublicationYear);
            }

            return query.Paginate(request, x => new BookDTO
            {
               Id = x.Id,
               BookName = x.Name,
               Description = x.Description,
               ArticleCode = x.ArticleCode,
               Isbn = x.Isbn,
               Author = x.Author.FirstName + " " + x.Author.LastName,
               Category = x.Category.Name,
               NumberOfPages = x.NumberOfPages,
               PublicationYear = x.PublicationYear,
               Publisher = x.Publisher.Name,
               Image = x.Image,
               Rating = x.Ratings.Average(r => (double?)r.Value),
               Discount = x.Discounts.OrderByDescending(d => d.DateFrom)
                                       .Select(d => (double?)d.Percentage)
                                       .FirstOrDefault(),
               DiscountName = x.Discounts.OrderByDescending(d => d.DateFrom)
                                          .Select(d => d.DiscountName.Name)
                                          .FirstOrDefault(),
               DiscountDateTo = x.Discounts.OrderByDescending(d => d.DateFrom)
                                            .Select(d => (DateTime?)d.DateTo)
                                            .FirstOrDefault(),
               Price = x.Prices.OrderByDescending(p => p.Date)
                                .Select(p => p.Amount)
                                .FirstOrDefault(),
            });

        }
    }
}
