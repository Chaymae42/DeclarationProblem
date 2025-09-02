using System.ComponentModel.DataAnnotations;

namespace Declaration.API.Models;

public class UpdateStationDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}
