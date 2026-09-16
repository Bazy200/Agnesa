using Application.DTO;
using Application.Queries.User;
using ASPKnjizara.DataAccess;
using Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ASPKnjizara.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ASPContext _context;
        private readonly UseCaseHandler _useCaseHandler;

        public UsersController(ASPContext context, UseCaseHandler useCaseHandler)
        {
            _context = context;
            _useCaseHandler = useCaseHandler;
        }

        // GET: api/<UsersController>
        [Authorize]
        [HttpGet]
        public IActionResult Get([FromServices] IGetUsersQuery query, [FromQuery] KeywordSearchDTO dTO)
        {
           return Ok(_useCaseHandler.ExecuteQuery(query,dTO));
        }

        // GET api/<UsersController>/me
        [Authorize]
        [HttpGet("me")]
        public IActionResult GetMe([FromQuery] Empty search, [FromServices] IGetCurrentUserQuery query)
            => Ok(_useCaseHandler.ExecuteQuery(query, search));

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<UsersController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<UsersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
