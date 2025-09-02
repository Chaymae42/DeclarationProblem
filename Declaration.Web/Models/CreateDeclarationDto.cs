namespace Declaration.Web.Models;

public class CreateDeclarationDto
{
    public int PersonId { get; set; }
    public int LineId { get; set; }
    public int StationId { get; set; }
    public int ProblemId { get; set; }
    public string? TmpNumber { get; set; }
}
