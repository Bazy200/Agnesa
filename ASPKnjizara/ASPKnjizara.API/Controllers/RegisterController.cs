using Application.Commands;
using Application.Commands.Users;
using Application.DTO;
using ASPKnjizara.DataAccess;
using Implementation;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ASPKnjizara.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private readonly ASPContext _context;
        private readonly UseCaseHandler _useCaseHandler;

        public RegisterController(ASPContext context, UseCaseHandler useCaseHandler)
        {
          _context = context;
          _useCaseHandler = useCaseHandler;
        }
        // GET: api/<RegisterController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        [HttpGet("{code}")]
        public IActionResult Activate(string code, [FromServices] IActivateAccountCommand command)
        {
            _useCaseHandler.ExecuteCommand(command, code);
            return Ok();
        }

        // POST api/<RegisterController>
        [HttpPost]
        public IActionResult Post([FromServices] IRegisterUserCommand command,[FromBody] RegisterUserDTO dto)
        {
           _useCaseHandler.ExecuteCommand(command, dto) ;
            return Created();
        }

        // PUT api/<RegisterController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<RegisterController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
