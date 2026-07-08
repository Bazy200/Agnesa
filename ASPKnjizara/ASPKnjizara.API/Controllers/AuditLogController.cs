using Application.Commands.AuditLog;
using Application.DTO;
using Application.Queries.AuthLog;
using ASPKnjizara.API.JWT;
using ASPKnjizara.DataAccess;
using Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ASPKnjizara.API.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class AuditLogController : ControllerBase
  {

    private readonly ASPContext _context;
    private readonly UseCaseHandler _useCaseHandler;

    public AuditLogController(ASPContext context, UseCaseHandler useCaseHandler)
    {
      _context = context;
      _useCaseHandler = useCaseHandler;
    }

    // GET: api/<AuditLogController>
    [Authorize]
    [HttpGet]
    public IActionResult Get([FromServices] IGetAuditLogQuery query, [FromQuery] AuditLogSearchDTO dto)
    {
      return Ok(_useCaseHandler.ExecuteQuery(query,dto));
    }

    // GET api/<AuditLogController>/5
    [HttpGet("{id}")]
    public string Get(int id)
    {
      return "value";
    }

    // POST api/<AuditLogController>
    [HttpPost]
    public void Post([FromBody] string value)
    {
    }

    // PUT api/<AuditLogController>/5
    [HttpPut("{id}")]
    public void Put(int id, [FromBody] string value)
    {
    }

    // DELETE api/<AuditLogController>/5
    [Authorize]
    [HttpDelete("{id}")]
    public IActionResult Delete(int id, [FromServices] IDeleteAuditLogCommand command)
    {
      _useCaseHandler.ExecuteCommand(command, id);
      return NoContent();
    }
  }
}
