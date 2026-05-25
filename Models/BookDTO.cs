using System.ComponentModel.DataAnnotations;

namespace PracticeProject.Models;

public sealed record BookDTO {
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string Author { get; set; } = string.Empty;

    [Range(1, 2100)]
    public int Year { get; set; }

    [Required]
    [StringLength(80)]
    public string Genre { get; set; } = string.Empty;

    public BookStatus Status { get; set; } = BookStatus.Available;

    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;
}
