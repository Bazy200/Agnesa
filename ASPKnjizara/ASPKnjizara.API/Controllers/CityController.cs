using Application.Commands.Cities;
using Application.DTO;
using Application.Queries.City;
using Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ASPKnjizara.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        private readonly UseCaseHandler _useCaseHandler;

        public CityController(UseCaseHandler useCaseHandler)
        {
            _useCaseHandler = useCaseHandler;
        }

        // GET: api/<CityController>
        [HttpGet]
        public IActionResult Get([FromServices] IGetCitiesQuery query, [FromQuery] KeywordSearchDTO dto)
        {
            return Ok(query.Execute(dto));
        }

        // GET api/<CityController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<CityController>
        [Authorize]
        [HttpPost]
        public IActionResult Post([FromServices] ICreateCityCommand command, [FromBody] CityDTO dto)
        {
            _useCaseHandler.ExecuteCommand(command, dto);
            return Created();
        }

        // PUT api/<CityController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<CityController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
