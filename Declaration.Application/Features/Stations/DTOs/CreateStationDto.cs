using System.ComponentModel.DataAnnotations;

namespace Declaration.Application.Features.Stations.DTOs;

public class CreateStationDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}
