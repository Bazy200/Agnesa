using Application.Commands.Books;
using Application.DTO;
using ASPKnjizara.DataAccess;
using Domain;
using FluentValidation;
using Implementation.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Implementation.UseCases.Commands.Books
{
    public class EfCreateBookCommand : EfUseCase, ICreateBookCommand
    {
        private readonly BookValidation _validator;

        public EfCreateBookCommand(ASPContext context, BookValidation validator) : base(context)
        {
            _validator = validator;
        }

        public string Id => "create-book";

        public string Name => "Create book";

        public void Execute(BookInputDTO data)
        {
            _validator.ValidateAndThrow(data);

            var book = new Book
            {
                Name = data.Name,
                ArticleCode = data.ArticleCode,
                Description = data.Description,
                Isbn = data.Isbn,
                NumberOfPages = data.NumberOfPages,
                PublicationYear = data.PublicationYear,
                Image = data.Image,
                Quantity = data.Quantity,
                CategoryId = data.CategoryId,
                PublisherId = data.PublisherId,
                AuthorId = data.AuthorId
            };

            book.Prices.Add(new Price
            {
                Amount = data.Price,
                Date = DateTime.UtcNow
            });

            _context.Books.Add(book);
            _context.SaveChanges();
        }
    }
}
