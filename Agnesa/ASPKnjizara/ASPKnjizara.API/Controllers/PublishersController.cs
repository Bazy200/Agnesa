using Application.Commands.Publishers;
using Application.DTO;
using Application.Queries.Publisher;
using Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ASPKnjizara.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublishersController : ControllerBase
    {
        private readonly UseCaseHandler _useCaseHandler;

        public PublishersController(UseCaseHandler useCaseHandler)
        {
            _useCaseHandler = useCaseHandler;
        }

        // GET: api/<PublishersController>
        [HttpGet]
        public IActionResult Get([FromServices] IGetPublishersQuery query, [FromQuery] KeywordSearchDTO dto)
        {
            return Ok(query.Execute(dto));
        }

        // GET api/<PublishersController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id, [FromServices] IGetPublisherByIdQuery query)
        {
            return Ok(_useCaseHandler.ExecuteQuery(query, id));
        }

        // POST api/<PublishersController>
        [Authorize]
        [HttpPost]
        public IActionResult Post([FromServices] ICreatePublisherCommand command, [FromBody] CreatePublisherDTO dto)
        {
            _useCaseHandler.ExecuteCommand(command, dto);
            return Created();
        }

        // PUT api/<PublishersController>/5
        [Authorize]
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] EditPublisherDTO dto, [FromServices] IEditPublisherCommand command)
        {
            dto.Id = id;
            _useCaseHandler.ExecuteCommand(command, dto);
            return NoContent();
        }

        // DELETE api/<PublishersController>/5
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id, [FromServices] IDeletePublisherCommand command)
        {
            _useCaseHandler.ExecuteCommand(command, id);
            return NoContent();
        }
    }
}
