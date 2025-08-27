namespace Declaration.Application.Features.Declarations.DTOs;

public class UpdateDeclarationStatusDto
{
    public int DeclarationId { get; set; }
    public int Status { get; set; }
    public string? Comment { get; set; }
}
