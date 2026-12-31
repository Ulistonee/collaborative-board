namespace CollabBoard.Server.Data;

public class User 
{
	public Guid Id { get; set; }
    public required string Nick { get; set; }
    public required string Color { get; set; }
    public required byte[] TokenHash { get; set; }
    public DateTime CreatedAt { get; set; }
}