// Declaration.Web/Services/ApiService.cs
using System.Net.Http.Json;

namespace Declaration.Web.Services;

public class ApiService
{
    private readonly IHttpClientFactory _http;
    public ApiService(IHttpClientFactory http) => _http = http;
    private HttpClient Client => _http.CreateClient("Api");

    // === Problems (aligné avec tes endpoints existants) ===
    public record ProblemDto(int Id, string NameProb);
    public class CreateProblemDto { public string NameProb { get; set; } = string.Empty; }

    public async Task<List<ProblemDto>> GetProblemsAsync(CancellationToken ct = default)
        => await Client.GetFromJsonAsync<List<ProblemDto>>("api/Problems", ct) ?? new();

    // ===== Lines =====
    public record LineDto(int Id, string Name, string? TeamLeaderName); // si TeamLeaderName n’existe pas dans ton API, il pourra être null
    public async Task<List<LineDto>> GetLinesAsync(CancellationToken ct = default)
        => await Client.GetFromJsonAsync<List<LineDto>>("api/Lines", ct) ?? new();

    public async Task<LineDto?> GetLineAsync(int id, CancellationToken ct = default)
        => await Client.GetFromJsonAsync<LineDto>($"api/Lines/{id}", ct);

    // ===== Persons (pour valider matricule) =====
    public record PersonDto(int Id, string FullName, string Role);
    public async Task<PersonDto?> GetPersonAsync(int id, CancellationToken ct = default)
        => await Client.GetFromJsonAsync<PersonDto>($"api/Persons/{id}", ct);


    public async Task<int> CreateProblemAsync(CreateProblemDto dto, CancellationToken ct = default)
    {
        var res = await Client.PostAsJsonAsync("api/Problems", dto, ct);
        res.EnsureSuccessStatusCode();
        var id = await res.Content.ReadFromJsonAsync<int>(cancellationToken: ct);
        return id;
    }
}
