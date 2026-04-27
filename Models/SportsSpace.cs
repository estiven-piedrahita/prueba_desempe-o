

using System.ComponentModel.DataAnnotations;

namespace pruebaDuvan.Models;

public class SportsSpace
{
    [Key]
    public int Id { get; set; }
    public string? Name { get; set; }
    public TypeSpace? TypeSpace { get; set; }
    public int? Capacity { get; set; }
    
    public Status Status { get; set; }
    public List<Reservation> reservations { get; set; }
}


public enum TypeSpace
{
    soccer,
    basketball,
    swimming,
    tennis,
    padel,
    volleyball,
}

public enum Status
{
    
}