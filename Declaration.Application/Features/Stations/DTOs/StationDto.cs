namespace Declaration.Application.Features.Stations.DTOs;

public class StationDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsDisabled { get; set; }
}
