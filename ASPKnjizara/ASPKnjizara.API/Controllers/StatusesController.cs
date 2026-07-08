using Application.DTO;
using Application.Queries.Status;
using ASPKnjizara.API.JWT;
using Implementation;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ASPKnjizara.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusesController : ControllerBase
    {
        private readonly UseCaseHandler _useCaseHandler;
        private readonly JwtHandler _jwtHandler;

        public StatusesController(UseCaseHandler useCaseHandler, JwtHandler jwtHandler)
        {
            _useCaseHandler = useCaseHandler;
            _jwtHandler = jwtHandler;

        }

        [HttpGet]
        public IActionResult Get([FromServices] IGetStatusQuery query, [FromQuery] KeywordSearchDTO dto)
            => Ok(_useCaseHandler.ExecuteQuery(query, dto));

        // GET api/<StatusesController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<StatusesController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<StatusesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<StatusesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
