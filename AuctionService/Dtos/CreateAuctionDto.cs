using System.ComponentModel.DataAnnotations;

namespace AuctionService.Dtos;

public record CreateAuctionDto
{
    [Required] public string Make { get; set; } = "";
    [Required] public string Model { get; set; } = "";
    [Required] public string Colour { get; set; } = "";
    [Required] public string Description { get; set; } = "";
    public int Year { get; set; }
    public int Mileage { get; set; }
    [Required] public string ImageUrl { get; set; } = "";
    public int? ReservePrice { get; set; }
    public DateTime AuctionEnd { get; set; }
};