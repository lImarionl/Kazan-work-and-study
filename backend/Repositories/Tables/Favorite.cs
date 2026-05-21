namespace KazanWork.Api.Repositories.Tables;

public class Favorite
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    public User? User { get; set; }
    
    public int PlaceId { get; set; }
    public WorkStudyPlace? Place { get; set; }
    
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}
