namespace Declaration.Application.Features.Lines.DTOs;

public class LineWithStatusDto
{
    public int Id { get; set; }
    public string NameLine { get; set; } = string.Empty;
    public string Customer { get; set; } = string.Empty;
    public string TeamLeader { get; set; } = string.Empty;
    
    // Statut de la ligne
    public int Status { get; set; } // 0 = OK, 1 = Déclaré, 2 = En maintenance
    public string StatusText { get; set; } = string.Empty;
    public string StatusIcon { get; set; } = string.Empty;
    public string StatusColor { get; set; } = string.Empty;
    
    // Dernière déclaration
    public DateTime? LastDeclarationDate { get; set; }
    public string? LastProblemName { get; set; }
    public string? LastTmpNumber { get; set; }
    
    // Compteurs
    public int TotalDeclarations { get; set; }
    public int ActiveDeclarations { get; set; }
    public int ResolvedDeclarations { get; set; }
}
