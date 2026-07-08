using ASPKnjizara.API.JWT;
using ASPKnjizara.DataAccess;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Net;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ASPKnjizara.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ASPContext _context;
        private readonly JwtHandler _jwtHandler;

        public AuthController(ASPContext context, JwtHandler jwtHandler)
        {
           _context = context;
           _jwtHandler = jwtHandler;
        }

        // POST api/<AuthController>
        [HttpPost]
        public IActionResult Post([FromBody] LoginRequest loginRequest)
        {
            var user = _context.Users.Where(x => x.Email == loginRequest.Email).FirstOrDefault();

            if(user == null || !BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.Password))
            {
                return Unauthorized("Pogrešni podaci za prijavu");
            }

            if (user.ActivatedAt == null)
            {
              return Unauthorized("Nalog nije aktiviran");
            }

            return Ok(_jwtHandler.MakeToken(user));

        }

        [Authorize]
        [HttpPost("logout")]
        public IActionResult LogOut()
        {
            if(!Request.Headers.ContainsKey("Authorization"))
            {
                return Unauthorized();
            }

            var header = Request.Headers["Authorization"].ToString();
            var split = header.Split(" ");

            if (split.Length != 2 || split[0] != "Bearer")
            {
                return Unauthorized();
            }

            var token = split[1];
            var handler = new JwtSecurityTokenHandler();    
            var jwtToken = handler.ReadJwtToken(token);

            string tokenId = jwtToken.Claims.FirstOrDefault(x => x.Type == "TokenId")?.Value;
            AuthToken jwt =  _context.AuthTokens.Include(x => x.RefreshToken).FirstOrDefault(x => x.TokenId == tokenId);

            if(jwt == null)
            {
                return NotFound();
            }

            var now = DateTime.UtcNow;

            if(jwt.Invalidated_at == null)
            {
                jwt.Invalidated_at = now;
            }

            if(jwt.RefreshToken.Invalidated_at == null)
            {
                jwt.RefreshToken.Invalidated_at = now;  
            }

            _context.SaveChanges();

            return NoContent();


        }

        [HttpPost("refresh")]
        public IActionResult Refresh([FromBody] RefreshTokenRequest request)
        {
            var refreshToken = _context.AuthTokens.Include(x => x.JwtToken)
                                                  .Include(x => x.User)
                                                  .FirstOrDefault(x => x.TokenId == request.refreshToken);

            if (refreshToken == null)
            {
                return NotFound();
            }

            if (DateTime.UtcNow > refreshToken.Expires_at)
            {
                return Unauthorized();
            }

            if (refreshToken.Invalidated_at.HasValue)
            {
                return Unauthorized();
            }

            refreshToken.JwtToken.Invalidated_at = DateTime.UtcNow;
            refreshToken.Invalidated_at = DateTime.UtcNow;

            return Ok(_jwtHandler.MakeToken(refreshToken.User));

        }
    }
}
