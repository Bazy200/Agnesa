using Application.Commands.Discounts;
using Application.DTO;
using ASPKnjizara.DataAccess;
using Domain;
using FluentValidation;
using Implementation.Validation;

namespace Implementation.UseCases.Commands.Discounts
{
    public class EfCreateDiscountCommand : EfUseCase, ICreateDiscountCommand
    {
        private readonly DiscountValidation _validator;

        public EfCreateDiscountCommand(ASPContext context, DiscountValidation validator) : base(context)
        {
            _validator = validator;
        }

        public string Id => "create-discount";

        public string Name => "Create discount";

        public void Execute(CreateDiscountDTO data)
        {
            _validator.ValidateAndThrow(data);

            var discount = new Discount
            {
                BookId = data.BookId,
                DiscountNameId = data.DiscountNameId,
                Percentage = data.Percentage,
                DateFrom = data.DateFrom,
                DateTo = data.DateTo
            };

            _context.Discounts.Add(discount);
            _context.SaveChanges();
        }
    }
}
