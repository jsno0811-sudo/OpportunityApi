using System.ComponentModel.DataAnnotations;

namespace OpportunityApi.Models;

public class Opportunity
{
    public Guid Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(4000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Type { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Country { get; set; } = string.Empty;

    [Required]
    public DateTime Deadline { get; set; }

    public bool IsFullyFunded { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
