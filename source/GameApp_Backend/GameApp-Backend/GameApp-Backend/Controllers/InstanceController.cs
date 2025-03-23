using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace GameApp_Backend.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class InstanceController : ControllerBase
{
	[HttpGet]
	public IActionResult GetInstance()
	{
		string hostname = Dns.GetHostName(); // Get container's unique hostname
		return Ok(new { Instance = hostname });
	}
}