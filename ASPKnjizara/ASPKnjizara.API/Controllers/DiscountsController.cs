using Application.Commands.Discounts;
using Application.DTO;
using Application.Queries.Discount;
using Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ASPKnjizara.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountsController : ControllerBase
    {
        private readonly UseCaseHandler _useCaseHandler;

        public DiscountsController(UseCaseHandler useCaseHandler)
        {
            _useCaseHandler = useCaseHandler;
        }
        // GET: api/<DiscountsController>
        [HttpGet]
        public IActionResult Get([FromServices] IGetDiscountsQuery query, [FromQuery] DiscountSearchDTO dto)
        {
          return Ok(_useCaseHandler.ExecuteQuery(query, dto));
        }

        // GET api/<DiscountsController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id, [FromServices] IGetDiscountByIdQuery query)
        {
            return Ok(_useCaseHandler.ExecuteQuery(query, id));
        }

        // POST api/<DiscountsController>
        [Authorize]
        [HttpPost]
        public IActionResult Post([FromBody] CreateDiscountDTO dto, [FromServices] ICreateDiscountCommand command)
        {
            _useCaseHandler.ExecuteCommand(command, dto);
            return StatusCode(201);
        }

        // PUT api/<DiscountsController>/5
        [Authorize]
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] EditDiscountDTO dto, [FromServices] IEditDiscountCommand command)
        {
            dto.Id = id;
            _useCaseHandler.ExecuteCommand(command, dto);
            return NoContent();
        }

        // DELETE api/<DiscountsController>/5
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id, [FromServices] IDeleteDiscountCommand command)
        {
            _useCaseHandler.ExecuteCommand(command, id);
            return NoContent();
        }
    }
}
