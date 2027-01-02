namespace AuctionService.Dtos;

public record UpdateAuctionDto
{
    public string? Model { get; set; }
    public string? Make { get; set; }
    public string? Description { get; set; }
    public string? Colour { get; set; }
    public int? Year { get; set; }
    public int? Mileage { get; set; }
};