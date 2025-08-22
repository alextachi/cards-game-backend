using GameCard.Core.SessionModule.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GameCard.Core.SessionModule.Presentation.Controllers
{
    [ApiController]
    [Route("api/session")]
    public class SessionController : ControllerBase
    {
        private readonly ISessionManager _sessionManager;

        public SessionController(ISessionManager sessionManager)
        {
            _sessionManager = sessionManager;
        }

        [HttpPost("create")]
        public IActionResult CreateSession([FromBody] CreateSessionRequest request)
        {
            try
            {
                Console.WriteLine($"CreateSession called with: {request.PlayerName}");

                if (string.IsNullOrEmpty(request.PlayerName))
                {
                    Console.WriteLine("Player name is empty");
                    return BadRequest("Player name is required");
                }

                var session = _sessionManager.CreateSession(request.PlayerName);
                Console.WriteLine($"Session created: {session.PlayerId}");

                Response.Cookies.Append("player-session", session.SessionToken, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Expires = session.ExpiresAt
                });

                return Ok(new
                {
                    session.PlayerId,
                    session.Name,
                    session.SessionToken,
                    ExpiresAt = session.ExpiresAt
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in CreateSession: {ex}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("validate")]
        public IActionResult ValidateSession()
        {
            var token = Request.Cookies["player-session"];

            if (string.IsNullOrEmpty(token) || !_sessionManager.ValidateSession(token))
                return Unauthorized();

            var session = _sessionManager.GetSession(token);
            return Ok(new
            {
                session.PlayerId,
                session.Name,
                ExpiresAt = session.ExpiresAt
            });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            var token = Request.Cookies["player-session"];

            if (!string.IsNullOrEmpty(token))
            {
                _sessionManager.RemoveSession(token);
                Response.Cookies.Delete("player-session");
            }

            return Ok(new { message = "Logged out successfully" });
        }
    }

    public class CreateSessionRequest
    {
        public string PlayerName { get; set; }
    }
}
