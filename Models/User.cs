using System.ComponentModel.DataAnnotations;

namespace pruebaDuvan.Models;

public class User
{
    [Key]
    public int Id { get; set; }
    public string? Username { get; set; }
    public string identityDocument { get; set; }
    public string? Phone { get; set; }
    [Required]
    public string Email { get; set; }
    
    public List<Reservation> reservations { get; set; }
    
}