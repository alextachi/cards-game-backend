using GameCard.Core.RoomModule.Application.DTO;
using GameCard.Core.RoomModule.Application.Interfaces;
using GameCard.Core.SessionModule.Domain.Entities;
using GameCard.Core.SessionModule.Infrastructure.Attributes;
using Microsoft.AspNetCore.Mvc;

namespace GameCard.Core.RoomModule.Presentation.Controllers
{
    [Route("api/rooms")]
    [ApiController]
    //[SessionAuth]
    public class RoomController : ControllerBase
    {
        private readonly IRoomManager _roomManager;

        public RoomController(IRoomManager roomManager) 
        {
            _roomManager = roomManager;
        }


        [HttpGet]
        public IActionResult GetRooms()
        {
            try
            {
                var rooms = _roomManager.GetAllRooms()
                    .Select(r => new RoomDto
                    {
                        Id = r.Id,
                        Name = r.Name,
                        Code = r.IsPrivate ? null : r.Code,
                        GameType = r.GameType,
                        PlayersCount = r.Players.Count,
                        IsPrivate = r.IsPrivate,
                    });

                return Ok(rooms);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to get rooms list" });
            }
        }

    }
}
