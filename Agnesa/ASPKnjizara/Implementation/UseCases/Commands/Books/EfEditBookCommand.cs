using Application.Commands.Books;
using Application.DTO;
using Application.Exceptions;
using ASPKnjizara.DataAccess;
using Domain;
using FluentValidation;
using Implementation.Validation;
using System;

namespace Implementation.UseCases.Commands.Books
{
    public class EfEditBookCommand : EfUseCase, IEditBookCommand
    {
        private readonly EditBookValidation _validator;

        public EfEditBookCommand(ASPContext context, EditBookValidation validator) : base(context)
        {
            _validator = validator;
        }

        public string Id => "edit-book";

        public string Name => "Edit book";

        public void Execute(EditBookDTO data)
        {
            var book = _context.Books.Find(data.Id);

            if (book == null)
            {
                throw new EntityNotFoundException("Book", data.Id);
            }

            _validator.ValidateAndThrow(data);

            book.Name = data.Name;
            book.ArticleCode = data.ArticleCode;
            book.Description = data.Description;
            book.Isbn = data.Isbn;
            book.NumberOfPages = data.NumberOfPages;
            book.PublicationYear = data.PublicationYear;
            book.Image = data.Image;
            book.Quantity = data.Quantity;
            book.CategoryId = data.CategoryId;
            book.PublisherId = data.PublisherId;
            book.AuthorId = data.AuthorId;

            book.Prices.Add(new Price
            {
                Amount = data.Price,
                Date = DateTime.UtcNow
            });

            _context.SaveChanges();
        }
    }
}
