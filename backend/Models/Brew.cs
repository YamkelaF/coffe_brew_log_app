using System.ComponentModel.DataAnnotations;

namespace backend.Models;

public class Brew
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Beans { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Method { get; set; } = string.Empty;

    [Required]
    [Range(1, 100)]
    public int CoffeeGrams { get; set; }

    [Required]
    [Range(1, 1000)]
    public int WaterGrams { get; set; }

    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }

    [Required]
    [MaxLength(500)]
    public string TastingNotes { get; set; } = string.Empty;
}