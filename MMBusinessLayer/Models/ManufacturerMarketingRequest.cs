namespace MMBusinessLayer.Models;

public class ManufacturerMarketingRequest
{
    public int ManufacturerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}
