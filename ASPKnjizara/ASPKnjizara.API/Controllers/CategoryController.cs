using Application.Commands.Categories;
using Application.DTO;
using Application.Queries.Category;

using ASPKnjizara.API.JWT;
using Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ASPKnjizara.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly UseCaseHandler _useCaseHandler;
        private readonly JwtHandler _jwtHandler;

        public CategoryController(UseCaseHandler useCaseHandler, JwtHandler jwtHandler)
        {
            _useCaseHandler = useCaseHandler;
            _jwtHandler = jwtHandler;
        }

        // GET: api/<CategoryController>
        [HttpGet]
        public IActionResult Get([FromServices] IGetCategoriesQuery query, [FromQuery] KeywordSearchDTO dto)
        {
            return Ok(_useCaseHandler.ExecuteQuery(query,dto));
        }

        // GET api/<CategoryController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id, [FromServices] IGetCategoryByIdQuery query)
        {
            return Ok(_useCaseHandler.ExecuteQuery(query, id));
        }

        // POST api/<CategoryController>
        [HttpPost]
        [Authorize]
        public IActionResult Post([FromServices] ICreateCategory command, [FromBody] CategoryDTO dto)
        {
            _useCaseHandler.ExecuteCommand(command, dto);
            return Created();
        }

        // PUT api/<CategoryController>/5
        [Authorize]
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] CategoryDTO dto, [FromServices] IEditCategoryCommand command)
        {
            dto.Id = id;
            _useCaseHandler.ExecuteCommand(command, dto);
            return NoContent();
        }

        // DELETE api/<CategoryController>/5
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id, [FromServices] IDeleteCategoryCommand command)
        {
            _useCaseHandler.ExecuteCommand(command, id);
            return NoContent();
        }
    }
}
