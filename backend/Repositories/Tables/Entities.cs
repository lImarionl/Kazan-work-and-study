using System.ComponentModel.DataAnnotations;

namespace KazanWork.Api.Repositories.Tables;

public class WorkStudyPlace
{
    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    public string Type { get; set; } = string.Empty; // Coworking, Library, Cafe
    
    public string Address { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    
    public bool HasWifi { get; set; }
    public bool HasFood { get; set; }
    public string NoiseLevel { get; set; } = string.Empty; // Low, Medium, High
    
    public decimal AverageCheck { get; set; }
    public double PowerOutletsRating { get; set; } // 1-5
    
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
