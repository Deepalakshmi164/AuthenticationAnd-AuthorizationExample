using AuthenticationAnd_AuthorizationExample.Data;
using AuthenticationAnd_AuthorizationExample.Model;
//using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using SecureApiNoJWT.Helpers;

namespace AuthenticationAnd_AuthorizationExample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AuthController (AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public IActionResult Register(String UserName, String Password, String role)
        {
            if (_context.users.Any(u => u.UserName == UserName))
                return BadRequest("User Already Exixts");

            var User = new UserModel
            {
                UserName = UserName,
                PasswordHash = PasswordHelper.HashPassword(Password),
                Role = role

            };
            _context.users.Add(User);
            _context.SaveChanges();
            return Ok("User Registered Sucessfully");
        }


        [HttpPost ("login")]
        public IActionResult Login([FromBody] LoginModel login)
        {
            var user = _context.users.FirstOrDefault(u => u.UserName == login.UserName);
            if (user == null || !PasswordHelper.VerifyPassword(user.PasswordHash, login.Password))
                return Unauthorized("Invalid Credentials");

            var token = Guid.NewGuid().ToString();
            user.SessionToken = token;
            _context.SaveChanges();

            return Ok(new {SessionToken= token});
        }
    }
}
