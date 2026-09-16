using Application.Commands.Books;
using Application.DTO;
using Application.Queries.Book;
using Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ASPKnjizara.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly UseCaseHandler _useCaseHandler;

        public BooksController(UseCaseHandler useCaseHandler)
        {
                _useCaseHandler = useCaseHandler;   
        }

        // GET: api/<BooksController>
        [HttpGet]
        public IActionResult Get([FromServices] IGetBooksQuery query, [FromQuery] BookSearchDTO dto)
        {
            return Ok(_useCaseHandler.ExecuteQuery(query, dto));
        }

        // GET api/<BooksController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id, [FromServices] IGetSingleBookQuery query)
        {
            return Ok(_useCaseHandler.ExecuteQuery(query,id));
        }

        // POST api/<BooksController>
        [Authorize]
        [HttpPost]
        public IActionResult Post([FromBody] BookInputDTO dto, [FromServices] ICreateBookCommand command)
        {
            _useCaseHandler.ExecuteCommand(command,dto);
            return StatusCode(201);

        }

        // PUT api/<BooksController>/5
        [Authorize]
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] EditBookDTO dTO, [FromServices] IEditBookCommand command)
        {
            dTO.Id = id;    
            _useCaseHandler.ExecuteCommand(command,dTO);
            return StatusCode(204);
        }

        // DELETE api/<BooksController>/5
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id, [FromServices] IDeleteBookCommand command)
        {
            _useCaseHandler.ExecuteCommand(command, id);
            return StatusCode(204);
        }
    }
}
