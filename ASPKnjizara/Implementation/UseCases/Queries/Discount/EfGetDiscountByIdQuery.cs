using Application.DTO;
using Application.Exceptions;
using Application.Queries.Discount;
using ASPKnjizara.DataAccess;

namespace Implementation.UseCases.Queries.Discount
{
    public class EfGetDiscountByIdQuery : EfUseCase, IGetDiscountByIdQuery
    {
        public EfGetDiscountByIdQuery(ASPContext context) : base(context)
        {
        }

        public string Id => "get-discount-by-id";

        public string Name => "Get discount by id";

        public EditDiscountDTO Execute(int data)
        {
            var discount = _context.Discounts.Find(data);

            if (discount == null)
            {
                throw new EntityNotFoundException("Discount", data);
            }

            return new EditDiscountDTO
            {
                Id = discount.Id,
                BookId = discount.BookId,
                DiscountNameId = discount.DiscountNameId,
                Percentage = discount.Percentage,
                DateFrom = discount.DateFrom,
                DateTo = discount.DateTo,
            };
        }
    }
}
