using Application.DTO;

namespace Application.Commands.Cart
{
    public interface IAddToCartCommand : ICommand<AddToCartDTO>
    {
    }
}
