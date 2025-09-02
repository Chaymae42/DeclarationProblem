using System.ComponentModel.DataAnnotations;

namespace Declaration.Application.Features.Stations.DTOs;

public class UpdateStationDto
{
    public int Id { get; set; }
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    public bool IsDisabled { get; set; }
}
