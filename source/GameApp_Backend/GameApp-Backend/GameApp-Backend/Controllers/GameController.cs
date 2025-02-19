using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameApp_Backend.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class GameController : ControllerBase
{
	private readonly GameContext _gameContext;
	public GameController(GameContext gameContext)
	{
		_gameContext = gameContext;
	}

	[HttpGet]
	public async Task<ActionResult<List<Game>>> GetAllGames()
	{
		List<Game> result = await _gameContext.Games.ToListAsync();
		return Ok(result);
	}
}
