using GameApp_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace GameApp_Backend;

public class GameContext : DbContext
{
	public GameContext(DbContextOptions<GameContext> options) : base(options)
	{
	}

	public DbSet<Game> Games { get; set; }
}
