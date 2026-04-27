using System.ComponentModel.DataAnnotations;

namespace pruebaDuvan.Models;

public class Reservation
{
    [Key]
    public int id { get; set; }
    
    public int userId { get; set; }
    public User user { get; set; }
    
    public int SportSpaceId { get; set; }
    public SportsSpace SportSpace { get; set; }
    public DateTime Date { get; set; }
    public DateTime startTime { get; set; }
    public DateTime endTime { get; set; }
    
    
    
    
    
    
}