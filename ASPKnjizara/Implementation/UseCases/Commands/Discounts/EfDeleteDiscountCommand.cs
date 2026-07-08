using Application.Commands.Discounts;
using Application.Exceptions;
using ASPKnjizara.DataAccess;

namespace Implementation.UseCases.Commands.Discounts
{
    public class EfDeleteDiscountCommand : EfUseCase, IDeleteDiscountCommand
    {
        public EfDeleteDiscountCommand(ASPContext context) : base(context)
        {
        }

        public string Id => "delete-discount";

        public string Name => "Delete discount";

        public void Execute(int data)
        {
            var discount = _context.Discounts.Find(data);

            if (discount == null)
            {
                throw new EntityNotFoundException("Discount", data);
            }

            _context.Discounts.Remove(discount);
            _context.SaveChanges();
        }
    }
}
