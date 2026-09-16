using Application.Commands.Authors;
using Application.DTO;
using Application.Queries.Author;
using Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ASPKnjizara.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly UseCaseHandler _useCaseHandler;

        public AuthorsController(UseCaseHandler useCaseHandler)
        {
            _useCaseHandler = useCaseHandler;
        }
        // GET: api/<AuthorsController>
        [HttpGet]
        public IActionResult Get([FromServices] IGetAuthorsQuery query, [FromQuery] AuthorsSearchDTO dto)
        {
            return Ok(_useCaseHandler.ExecuteQuery(query,dto));
        }

        // GET api/<AuthorsController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id, [FromServices] IGetSingleAuthorQuery query)
        {
            return Ok(_useCaseHandler.ExecuteQuery(query,id));
        }

        // PUT api/<AuthorsController>/5
        [Authorize]
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] EditAuthorDTO dto, [FromServices] IEditAuthorCommand command)
        {
            dto.Id = id;
            _useCaseHandler.ExecuteCommand(command, dto);
            return StatusCode(204);
        }

        // POST api/<AuthorsController>
        [Authorize]
        [HttpPost]
        public IActionResult Post([FromBody] CreateAuthorDTO dto, [FromServices] ICreateAuthorCommand command)
        {
            _useCaseHandler.ExecuteCommand(command, dto);
            return StatusCode(201);
        }

        // DELETE api/<AuthorsController>/5
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id, [FromServices] IDeleteAuthorCommand command)
        {
            _useCaseHandler.ExecuteCommand(command, id);
            return StatusCode(204);
        }
    }
}
