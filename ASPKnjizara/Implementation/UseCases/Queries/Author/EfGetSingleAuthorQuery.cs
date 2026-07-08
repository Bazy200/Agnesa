using Application.DTO;
using Application.Exceptions;
using Application.Queries.Author;
using ASPKnjizara.DataAccess;
using System;
using System.Collections.Generic;
using System.Text;

namespace Implementation.UseCases.Queries.Author
{
    public class EfGetSingleAuthorQuery : EfUseCase, IGetSingleAuthorQuery
    {
        public EfGetSingleAuthorQuery(ASPContext context) 
            : base(context)
        {
        }

        public string Id => "get-single-author";

        public string Name => "Get single author";

        public AuthorDTO Execute(int request)
        {
            var author = _context.Authors.Find(request);

            if (author == null) throw new EntityNotFoundException("Author", request);

            return new AuthorDTO
            {
                Id = author.Id,
                Biography = author.Biography,
                BirthYear = author.BirthYear,
                DeathYear = author.DeathYear,
                FirstName = author.FirstName,
                LastName = author.LastName,
                Nationality = author.Nationality,
                Image = author.Image,
                Books = author.Books.Select(x => new BookDTO
                {
                    Id = x.Id,
                    BookName = x.Name,
                    Image = x.Image,
                    ArticleCode = x.ArticleCode,    
                    Category = x.Category.Name,
                    Description = x.Description,    
                    Discount = x.Discounts.OrderByDescending(d => d.DateFrom).Select(d => d.Percentage).FirstOrDefault(),
                    Price = x.Prices.OrderByDescending(p => p.Date).Select(p => p.Amount).FirstOrDefault(),
                    Isbn = x.Isbn,
                    NumberOfPages = x.NumberOfPages,
                    PublicationYear = x.PublicationYear,
                    Rating = x.Ratings.Average(r => (double?)r.Value),
                    Author = x.Author.FirstName + " " + x.Author.LastName,
                    Publisher = x.Publisher.Name
                })
            };
        }
    }
}
