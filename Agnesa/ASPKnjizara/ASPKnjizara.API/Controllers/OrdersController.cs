using Application;
using Application.Commands.Orders;
using Application.DTO;
using Application.Queries.Orders;
using ASPKnjizara.DataAccess;
using Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ASPKnjizara.API.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class OrdersController : ControllerBase
  {
    private readonly ASPContext _context;
    private readonly UseCaseHandler _useCaseHandler;

    public OrdersController(ASPContext context, UseCaseHandler useCaseHandler)
    {
        _context = context;
        _useCaseHandler = useCaseHandler;
    }

    // GET: api/<OrdersController>
    [Authorize]
    [HttpGet]
    public IActionResult Get([FromServices] IGetOrdersQuery query, [FromQuery] OrderSearchDTO dto)
    {
      return Ok(_useCaseHandler.ExecuteQuery(query,dto));
    }

    // GET api/<OrdersController>/my
    [Authorize]
    [HttpGet("my")]
    public IActionResult GetMy([FromQuery] PageSearch search, [FromServices] IGetMyOrdersQuery query)
        => Ok(_useCaseHandler.ExecuteQuery(query, search));

    // GET api/<OrdersController>/5
    [HttpGet("{id}")]
    public string Get(int id)
    {
      return "value";
    }

    // POST api/<OrdersController>
    [Authorize]
    [HttpPost]
    public IActionResult Post([FromServices] ICreateOrderCommand command, [FromServices] IApplicationUser user)
    {
        _useCaseHandler.ExecuteCommand(command, user.Id);
        return StatusCode(201);
    }

    // PUT api/<OrdersController>/5
    [Authorize]
    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] EditOrderDTO dto, [FromServices] IEditOrderCommand command)
    {
        dto.Id = id;
        _useCaseHandler.ExecuteCommand(command, dto);
        return NoContent();
    }

    // DELETE api/<OrdersController>/5
    [HttpDelete("{id}")]
    public void Delete(int id)
    {
    }
  }
}
