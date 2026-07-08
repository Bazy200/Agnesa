using Application;
using Application.Commands.Orders;
using ASPKnjizara.DataAccess;
using Domain;
using FluentValidation;
using FluentValidation.Results;

namespace Implementation.UseCases.Commands.Orders
{
    public class EfCreateOrderCommand : EfUseCase, ICreateOrderCommand
    {
        private readonly IApplicationUser _user;

        public EfCreateOrderCommand(ASPContext context, IApplicationUser user)
            : base(context)
        {
            _user = user;
        }

        public string Id => "create-order";
        public string Name => "Create order";

        public void Execute(int data)
        {
            var items = _context.Carts
                .Where(x => x.UserId == _user.Id)
                .Select(x => new
                {
                    x.BookId,
                    x.Quantity,
                    BookName = x.Book.Name,
                    BookQuantity = x.Book.Quantity,
                    CurrentPrice = x.Book.Prices
                        .OrderByDescending(p => p.Date)
                        .Select(p => p.Amount)
                        .FirstOrDefault()
                })
                .ToList();

            if (!items.Any()) return;

            foreach (var item in items)
            {
                if (item.BookQuantity < item.Quantity)
                    throw new ValidationException(new[]
                    {
                        new ValidationFailure("quantity",
                            $"Nema dovoljno primeraka knjige '{item.BookName}'. Na stanju: {item.BookQuantity}")
                    });
            }

            var order = new Order
            {
                Date = DateTime.UtcNow,
                UserId = _user.Id
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            var bookIds = items.Select(x => x.BookId).ToList();
            var books = _context.Books
                .Where(x => bookIds.Contains(x.Id))
                .ToDictionary(x => x.Id);

            foreach (var item in items)
            {
                _context.OrderItems.Add(new OrderItem
                {
                    Quantity = item.Quantity,
                    Price = item.CurrentPrice,
                    OrderId = order.Id,
                    BookId = item.BookId
                });

                books[item.BookId].Quantity -= item.Quantity;
            }

            var cart = _context.Carts.Where(x => x.UserId == _user.Id);

            _context.Carts.RemoveRange(cart);
            _context.SaveChanges();
        }
    }
}
