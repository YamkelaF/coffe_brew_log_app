namespace backend.DTOs;

public class BrewDto
{
    public int Id { get; set; }

    public string Beans { get; set; } = string.Empty;

    public string Method { get; set; } = string.Empty;

    public int CoffeeGrams { get; set; }

    public int WaterGrams { get; set; }

    public int Rating { get; set; }

    public string TastingNotes { get; set; } = string.Empty;
}