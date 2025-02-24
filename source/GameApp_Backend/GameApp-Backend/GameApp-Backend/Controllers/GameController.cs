using GameApp_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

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
	public async Task<ActionResult<List<GameDTO>>> GetAllGames()
	{
		List<GameDTO> resultDTO = await _gameContext.Games
									.Select(x => GameToDTO(x))
									.ToListAsync();

		return Ok(resultDTO);
	}

	[HttpGet("{id}")]
	public async Task<ActionResult<GameDTO>> GetGame(long id)
	{
		Game result = await _gameContext.Games.SingleAsync(x => x.Id == id);
		return Ok(GameToDTO(result));
	}

	[HttpPost]
	public async Task<ActionResult<GameDTO>> AddGame(GameDTO gameDTO)
	{
		Game _game = DTOToGame(gameDTO);

		_gameContext.Games.Add(_game);
		await _gameContext.SaveChangesAsync();

		return Ok(GameToDTO(_game));
	}

	[HttpPut("{id}")]
	public async Task<ActionResult<GameDTO>> EditGameById(long id, GameDTO gameDTO)
	{
		Game game = await _gameContext.Games.SingleAsync(x => x.Id == id);

		game.Name = gameDTO.Name;
		game.Description = gameDTO.Description;
		game.Rating = game.Rating;
		game.Picture = gameDTO.Picture;

		await _gameContext.SaveChangesAsync();
		return Ok(GameToDTO(game));
	}

	[HttpDelete("{id}")]
	public async Task<ActionResult<GameDTO>> RemoveGameById(long id)
	{
		Game result = await _gameContext.Games.SingleAsync(x => x.Id == id);
		
		_gameContext.Remove(result);
		await _gameContext.SaveChangesAsync();

		return GameToDTO(result);
	}


	private static Game DTOToGame(GameDTO gameDTO) => new Game
	{
		Id = gameDTO.Id,
		Name = gameDTO.Name,
		Description = gameDTO.Description,
		Rating = gameDTO.Rating,
		Picture = gameDTO.Picture
	};

	private static GameDTO GameToDTO(Game game) => new GameDTO
	{
		Id = game.Id,
		Name = game.Name,
		Description = game.Description,
		Rating = game.Rating,
		Picture = game.Picture
	};
}
