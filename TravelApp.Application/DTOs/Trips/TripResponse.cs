namespace TravelApp.Application.DTOs.Trips;

public class TripResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}
