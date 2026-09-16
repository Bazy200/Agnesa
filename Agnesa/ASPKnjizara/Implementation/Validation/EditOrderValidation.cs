using Application.DTO;
using ASPKnjizara.DataAccess;
using FluentValidation;

namespace Implementation.Validation
{
    public class EditOrderValidation : AbstractValidator<EditOrderDTO>
    {
        private readonly ASPContext _ctx;

        public EditOrderValidation(ASPContext context)
        {
            _ctx = context;

            RuleFor(x => x.StatusId)
                .GreaterThan(0).WithMessage("Status je obavezan.")
                .Must(StatusExists).WithMessage("Izabrani status ne postoji.");
        }

        private bool StatusExists(int id)
        {
            return _ctx.Statuses.Any(s => s.Id == id);
        }
    }
}
