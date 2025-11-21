using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using VisualSoftechApi.Models;
using VisualSoftechApi.Services;

namespace VisualSoftechApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly DbHelper _db;
        private readonly JwtService _jwt;

        public AuthController(DbHelper db, JwtService jwt)
        {
            _db = db;
            _jwt = jwt;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest req)
        {
            if (req == null)
                return BadRequest(new ApiResponse { Success = false, Message = "Invalid request" });

            var sql = "SELECT * FROM app_user WHERE username=@u AND password_hash=@p";

            var dt = _db.ExecuteDataTable(sql,
                new SqlParameter("@u", req.Username),
                new SqlParameter("@p", req.Password));

            if (dt.Rows.Count == 0)
                return Unauthorized(new ApiResponse { Success = false, Message = "Invalid Username or Password" });

            string token = _jwt.GenerateToken(req.Username);

            return Ok(new ApiResponse
            {
                Success = true,
                Message = "Login successful",
                Data = new { token }
            });
        }
    }
}