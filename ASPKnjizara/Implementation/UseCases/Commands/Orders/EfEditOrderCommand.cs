using Application.Commands.Orders;
using Application.DTO;
using Application.Exceptions;
using ASPKnjizara.DataAccess;
using FluentValidation;
using Implementation.Validation;

namespace Implementation.UseCases.Commands.Orders
{
    public class EfEditOrderCommand : EfUseCase, IEditOrderCommand
    {
        private readonly EditOrderValidation _validation;

        public EfEditOrderCommand(ASPContext context, EditOrderValidation validation) : base(context)
        {
            _validation = validation;
        }

        public string Id => "edit-order";
        public string Name => "Edit order";

        public void Execute(EditOrderDTO data)
        {
            _validation.ValidateAndThrow(data);

            var order = _context.Orders.Find(data.Id);

            if (order == null)
            {
              throw new EntityNotFoundException("Order", data.Id);
            }

            order.StatusId = data.StatusId;
            _context.SaveChanges();
        }
    }
}
