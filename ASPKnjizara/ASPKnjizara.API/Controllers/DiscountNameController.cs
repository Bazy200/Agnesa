using Application.Commands.DiscountNames;
using Application.DTO;
using Application.Queries.DiscountName;
using ASPKnjizara.DataAccess;
using Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ASPKnjizara.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountNameController : ControllerBase
    {
        private readonly ASPContext _context;   
        private readonly UseCaseHandler _useCaseHandler;

        public DiscountNameController(UseCaseHandler useCaseHandler, ASPContext context)
        {
            _useCaseHandler = useCaseHandler;
            _context = context; 
        }

        // GET: api/<DiscountNameController>
        [HttpGet]
        public IActionResult Get([FromServices] IGetDiscountNamesQuery query, [FromQuery] KeywordSearchDTO dTO)
        {
            return Ok(_useCaseHandler.ExecuteQuery(query, dTO));
        }

        // GET api/<DiscountNameController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<DiscountNameController>
        [Authorize]
        [HttpPost]
        public IActionResult Post([FromServices] ICreateDiscountNameCommand command, [FromBody] DiscountNameDTO dto)
        {
            _useCaseHandler.ExecuteCommand(command, dto);
            return Created();
        }

        // PUT api/<DiscountNameController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<DiscountNameController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
