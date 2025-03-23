using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using GameApp_Backend;
using Microsoft.AspNetCore.Cors.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<GameContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.WebHost.UseUrls("http://*:7182");

//Allow CORS from front-end
var corsPolicy = "_allowFrontend";
builder.Services.AddCors(options =>
{
	options.AddPolicy(name: corsPolicy,
		policy =>
		{
			policy.WithOrigins("http://localhost:8080")
				  .AllowAnyMethod()
				  .AllowAnyHeader();
		});
});

var app = builder.Build();

app.UseCors(corsPolicy);

// Apply EF Core Migrations (with retry logic)
using (var scope = app.Services.CreateScope())
{
	var db = scope.ServiceProvider.GetRequiredService<GameContext>();

	for (int i = 0; i < 5; i++) // Retry up to 5 times
	{
		try
		{
			db.Database.Migrate();
			Console.WriteLine("Database migration successful!");
			break;
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Database migration failed. Retrying... {i + 1}/5");
			Console.WriteLine(ex.Message);
			Thread.Sleep(5000); // Wait 5 seconds before retrying
		}
	}
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

// Remove HTTPS redirection in Docker (unless certificates are configured)
if (!app.Environment.IsProduction())
{
	app.UseHttpsRedirection();
}

app.UseAuthorization();
app.MapControllers();
app.Run();
