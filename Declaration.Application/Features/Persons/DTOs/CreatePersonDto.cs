// src/Core/Declaration.Application/Features/Persons/DTOs/CreatePersonDto.cs
namespace Declaration.Application.Features.Persons.DTOs;

public class CreatePersonDto
{
    public int Id { get; set; }                 // matricule saisi
    public string FullName { get; set; } = default!;
    public string Role { get; set; } = default!;
}
