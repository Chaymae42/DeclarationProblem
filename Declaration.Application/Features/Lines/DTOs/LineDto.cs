// src/Core/Declaration.Application/Features/Lines/DTOs/LineDto.cs
namespace Declaration.Application.Features.Lines.DTOs;

public class LineDto
{
    public int Id { get; set; }
    public string NameLine { get; set; } = default!;
    public string? TeamLeader { get; set; }
    public string? Customer { get; set; }
}
