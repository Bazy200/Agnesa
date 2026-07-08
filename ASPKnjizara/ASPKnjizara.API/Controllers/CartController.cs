using Application;
using Application.Commands.Cart;
using Application.DTO;
using Application.Queries.Cart;
using Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace ASPKnjizara.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly UseCaseHandler _useCaseHandler;

        public CartController(UseCaseHandler useCaseHandler)
        {
            _useCaseHandler = useCaseHandler;
        }
        // GET api/cart
        [Authorize]
        [HttpGet]
        public IActionResult Get([FromServices] IGetCartQuery query, [FromServices] IApplicationUser user)
            => Ok(_useCaseHandler.ExecuteQuery(query, user.Id));

        // POST api/cart
        [Authorize]
        [HttpPost]
        public IActionResult Post([FromBody] AddToCartDTO dto, [FromServices] IAddToCartCommand command)
        {
            _useCaseHandler.ExecuteCommand(command, dto);
            return StatusCode(201);
        }

        // PUT api/cart/5
        [Authorize]
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] UpdateCartQuantityDTO dto, [FromServices] IUpdateCartQuantityCommand command)
        {
            dto.Id = id;
            _useCaseHandler.ExecuteCommand(command, dto);
            return NoContent();
        }

        // DELETE api/cart/5
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id, [FromServices] IRemoveFromCartCommand command)
        {
            _useCaseHandler.ExecuteCommand(command, id);
            return StatusCode(204);
        }

        [Authorize]
        [HttpDelete]
        public IActionResult Clear([FromServices] IClearCartCommand command, [FromServices] IApplicationUser user)
        {
            _useCaseHandler.ExecuteCommand(command, user.Id);
            return StatusCode(204);
        }
    }
}
