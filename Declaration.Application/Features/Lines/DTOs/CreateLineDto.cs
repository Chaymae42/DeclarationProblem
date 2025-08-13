// src/Core/Declaration.Application/Features/Lines/DTOs/CreateLineDto.cs
namespace Declaration.Application.Features.Lines.DTOs;

public class CreateLineDto
{
    public string NameLine { get; set; } = default!;
    public string? TeamLeader { get; set; }
    public string? Customer { get; set; }
}
