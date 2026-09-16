using Application.Commands.Books;
using Application.Exceptions;
using ASPKnjizara.DataAccess;
using System;
using System.Collections.Generic;
using System.Text;

namespace Implementation.UseCases.Commands.Books
{
    public class EfDeleteBookCommand : EfUseCase, IDeleteBookCommand
    {
        public EfDeleteBookCommand(ASPContext context) : base(context)
        {
        }

        public string Id => "delete-book";

        public string Name => "Delete Book";

        public void Execute(int data)
        {
            var book = _context.Books.Find(data);

            if(book == null)
            {
                throw new EntityNotFoundException("Book", data);
            }

            if(_context.OrderItems.Any(x => x.BookId == data))
            {
                book.DeletedAt = DateTime.UtcNow;
                _context.SaveChanges();
                return;
            }

            _context.Discounts.RemoveRange(book.Discounts);
            _context.Prices.RemoveRange(book.Prices);
            _context.Books.Remove(book);
            _context.SaveChanges();
            return;
        }
    }
}
