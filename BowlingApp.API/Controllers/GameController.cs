using BowlingApp.API.Data;
using BowlingApp.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace BowlingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : ControllerBase
    {
        // For mock purposes, we use static storage
        private static List<Game> _mockGames = new List<Game>();
        private static int _nextGameId = 1;

        // POST: api/Game
        [HttpPost]
        public ActionResult<Game> CreateGame([FromBody] List<string> playerNames)
        {
            if (playerNames == null || playerNames.Count == 0)
                return BadRequest("Provide at least one player.");

            var game = new Game
            {
                Id = _nextGameId++,
                Players = playerNames.Select((name, index) => new Player
                {
                    Id = index + 1,
                    Name = name,
                    Frames = new List<Frame>()
                }).ToList()
            };

            // Initialize 10 frames per player
            foreach (var player in game.Players)
            {
                for (int i = 0; i < 10; i++)
                    player.Frames.Add(new Frame { FrameNumber = i + 1 });
            }

            _mockGames.Add(game);

            return Ok(game);
        }

        // GET: api/Game/5
        [HttpGet("{id}")]
        public ActionResult<Game> GetGame(int id)
        {
            var game = _mockGames.FirstOrDefault(g => g.Id == id);
            if (game == null)
                return NotFound("Game not found.");

            return Ok(game);
        }

        // POST: api/Game/5/roll
        [HttpPost("{gameId}/roll")]
        public IActionResult Roll(int gameId, [FromBody] RollRequest request)
        {
            var game = _mockGames.FirstOrDefault(g => g.Id == gameId);
            if (game == null)
                return NotFound("Game not found.");

            var player = game.Players.FirstOrDefault(p => p.Id == request.PlayerId);
            if (player == null)
                return NotFound("Player not found.");

            // Find first incomplete frame
            var frame = player.Frames.FirstOrDefault(f => !f.IsComplete);
            if (frame == null)
                return BadRequest("All frames completed.");

            // Simple mock logic: fill Roll1, then Roll2
            if (frame.Roll1 == null)
                frame.Roll1 = request.Pins;
            else if (frame.Roll2 == null)
                frame.Roll2 = request.Pins;

            // Mark frame complete if both rolls done or strike
            if ((frame.Roll1 == 10) || (frame.Roll1 != null && frame.Roll2 != null))
                frame.IsComplete = true;

            // Simple scoring: sum of rolls
            frame.Score = (frame.Roll1 ?? 0) + (frame.Roll2 ?? 0);

            return Ok(new
            {
                Message = $"Player {player.Name} rolled {request.Pins} pins in frame {frame.FrameNumber}",
                Frame = frame
            });
        }
    }

    // DTO for roll
    public class RollRequest
    {
        public int PlayerId { get; set; }
        public int Pins { get; set; }
    }

    // Mock models
    public class Game
    {
        public int Id { get; set; }
        public List<Player> Players { get; set; } = new List<Player>();
    }

    public class Player
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Frame> Frames { get; set; } = new List<Frame>();
    }

    public class Frame
    {
        public int FrameNumber { get; set; }
        public int? Roll1 { get; set; }
        public int? Roll2 { get; set; }
        public int Score { get; set; }
        public bool IsComplete { get; set; } = false;
    }
}
