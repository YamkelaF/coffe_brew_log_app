using System.ComponentModel.DataAnnotations;

namespace backend.DTOs;

public class CreateBrewDto
{
    [Required]
    [MaxLength(100)]
    public string Beans { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Method { get; set; } = string.Empty;

    [Range(1, 100)]
    public int CoffeeGrams { get; set; }

    [Range(1, 1000)]
    public int WaterGrams { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [Required]
    [MaxLength(500)]
    public string TastingNotes { get; set; } = string.Empty;
}