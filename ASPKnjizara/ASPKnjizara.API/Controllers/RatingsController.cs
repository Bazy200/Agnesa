using Application.Commands.Ratings;
using Application.DTO;
using Application.Queries.Book;
using Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ASPKnjizara.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RatingsController : ControllerBase
    {
        private readonly UseCaseHandler _useCaseHandler;

        public RatingsController(UseCaseHandler useCaseHandler)
        {
            _useCaseHandler = useCaseHandler;
        }

        // GET: api/ratings?bookId=5
        [HttpGet]
        public IActionResult Get([FromQuery] int bookId, [FromServices] IGetBookRatingsQuery query)
            => Ok(_useCaseHandler.ExecuteQuery(query, bookId));

        // POST: api/ratings
        [Authorize]
        [HttpPost]
        public IActionResult Post([FromBody] RatingDTO dto, [FromServices] ICreateRatingCommand command)
        {
            _useCaseHandler.ExecuteCommand(command, dto);
            return StatusCode(201);
        }
    }
}
