using HealthcareAPI.DTOs;
using HealthcareAPI.Repositories;
using HealthcareAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HealthcareAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserRepository _users;
        private readonly JwtTokenService _jwt;
        private readonly AuditLogRepository _audit;

        public AuthController(UserRepository users, JwtTokenService jwt, AuditLogRepository audit)
        {
            _users = users;
            _jwt = jwt;
            _audit = audit;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterRequest request)
        {
            if (_users.GetByEmail(request.Email) != null)
                return Conflict(new { message = "Email already registered." });

            var allowedRoles = new[] { "Doctor", "Patient", "Nurse", "Pharmacy" };
            if (!allowedRoles.Contains(request.Role))
                return BadRequest(new { message = "Role must be one of Doctor, Patient, Nurse, Pharmacy." });

            var hash = BCrypt.Net.BCrypt.HashPassword(request.Password);
            var userId = _users.CreateUserWithRoleProfile(request.FullName, request.Email, hash, request.Role);

            _audit.Log(userId, "Register", "User", userId.ToString(), $"Role={request.Role}", HttpContext.Connection.RemoteIpAddress?.ToString());

            var user = _users.GetById(userId)!;
            var token = _jwt.GenerateToken(user);
            return Ok(new AuthResponse { Token = token, UserId = user.UserId, FullName = user.FullName, Role = user.RoleName });
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            var user = _users.GetByEmail(request.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return Unauthorized(new { message = "Invalid email or password." });

            if (!user.IsActive)
                return Unauthorized(new { message = "Account is disabled." });

            _audit.Log(user.UserId, "Login", "User", user.UserId.ToString(), null, HttpContext.Connection.RemoteIpAddress?.ToString());

            var token = _jwt.GenerateToken(user);
            return Ok(new AuthResponse { Token = token, UserId = user.UserId, FullName = user.FullName, Role = user.RoleName });
        }
    }
}
