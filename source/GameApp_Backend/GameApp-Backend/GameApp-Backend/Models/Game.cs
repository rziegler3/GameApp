namespace GameApp_Backend.Models;

public class Game
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int Rating { get; set; }
    public byte[] Picture { get; set; }
}
