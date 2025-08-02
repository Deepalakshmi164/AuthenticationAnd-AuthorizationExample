using AuthenticationAnd_AuthorizationExample.Data;
using Microsoft.AspNetCore.Mvc;
//using SecureApiNoJWT.Data;

namespace SecureApiNoJWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ValuesController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ Authentication check using Session Token
        [HttpGet("secure-data")]
        public IActionResult GetSecureData([FromHeader] string sessionToken)
        {
            var user = _context.users.FirstOrDefault(u => u.SessionToken == sessionToken);
            if (user == null)
                return Unauthorized("Invalid or expired session token");

            return Ok($"Hello {user.UserName}, you are authenticated!");
        }

        // ✅ Authorization: Only Admins
        [HttpGet("admin-data")]
        public IActionResult GetAdminData([FromHeader] string sessionToken)
        {
            var user = _context.users.FirstOrDefault(u => u.SessionToken == sessionToken);
            if (user == null)
                return Unauthorized("Invalid session token");

            if (user.Role != "Admin")
                return Forbid("Admins only!");

            return Ok("This data is accessible only to Admins.");
        }
    }
}
