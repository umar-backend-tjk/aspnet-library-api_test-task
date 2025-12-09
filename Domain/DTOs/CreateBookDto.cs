using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs;

public class CreateBookDto
{
    [Required]
    [StringLength(50), MinLength(5)]
    public string Title { get; set; } = null!;
    
    [Required]
    [StringLength(50), MinLength(5)]
    public string Author { get; set; } = null!;
    
    [Required]
    [Range(1, 2025)]
    public required int PublishYear { get; set; }
}