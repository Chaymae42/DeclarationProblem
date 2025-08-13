// src/Core/Declaration.Application/Features/Persons/DTOs/PersonDto.cs
namespace Declaration.Application.Features.Persons.DTOs;

public class PersonDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = default!;
    public string Role { get; set; } = default!;
}
