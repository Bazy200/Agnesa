using Application.Commands.Discounts;
using Application.DTO;
using Application.Exceptions;
using ASPKnjizara.DataAccess;
using FluentValidation;
using Implementation.Validation;

namespace Implementation.UseCases.Commands.Discounts
{
    public class EfEditDiscountCommand : EfUseCase, IEditDiscountCommand
    {
        private readonly EditDiscountValidation _validator;

        public EfEditDiscountCommand(ASPContext context, EditDiscountValidation validator) : base(context)
        {
            _validator = validator;
        }

        public string Id => "edit-discount";

        public string Name => "Edit discount";

        public void Execute(EditDiscountDTO data)
        {
            var discount = _context.Discounts.Find(data.Id);

            if (discount == null)
            {
                throw new EntityNotFoundException("Discount", data.Id);
            }

            _validator.ValidateAndThrow(data);

            discount.BookId = data.BookId;
            discount.DiscountNameId = data.DiscountNameId;
            discount.Percentage = data.Percentage;
            discount.DateFrom = data.DateFrom;
            discount.DateTo = data.DateTo;

            _context.SaveChanges();
        }
    }
}
