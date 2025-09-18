using Declaration.Web.ApiClient;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using System.Text.Json;

namespace Declaration.Web.Services;

public class SimpleAuthService
{
    private readonly Declaration.Web.ApiClient.ApiClient _apiClient;
    private readonly ILogger<SimpleAuthService> _logger;
    private readonly IJSRuntime _jsRuntime;
    private PersonDto? _currentUser;
    private bool _isAuthenticated = false;
    private Timer? _inactivityTimer;
    private DateTime _lastActivity = DateTime.UtcNow;
    private readonly TimeSpan _inactivityTimeout = TimeSpan.FromMinutes(15); // 15 minutes

    public SimpleAuthService(Declaration.Web.ApiClient.ApiClient apiClient, ILogger<SimpleAuthService> logger, IJSRuntime jsRuntime)
    {
        _apiClient = apiClient;
        _logger = logger;
        _jsRuntime = jsRuntime;
    }

    public bool IsAuthenticated => _isAuthenticated;
    public PersonDto? CurrentUser => _currentUser;
    public string? UserName => _currentUser?.FullName;
    public string? UserMatricule => _currentUser?.Id.ToString();

    public async Task InitializeAsync()
    {
        try
        {
            var matricule = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "auth_matricule");
            if (!string.IsNullOrEmpty(matricule))
            {
                await LoginAsync(matricule);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'initialisation de l'authentification");
        }
    }

    public async Task<bool> LoginAsync(string matricule)
    {
        try
        {
            _logger.LogInformation("Tentative de connexion avec le matricule: {Matricule}", matricule);

            if (string.IsNullOrWhiteSpace(matricule))
            {
                _logger.LogWarning("Matricule vide fourni");
                return false;
            }

            // Récupérer toutes les personnes
            var persons = await _apiClient.Persons_GetAllAsync();
            if (persons == null || !persons.Any())
            {
                _logger.LogWarning("Aucune personne trouvée dans la base de données");
                return false;
            }

            // Chercher la personne par matricule (ID)
            var person = persons.FirstOrDefault(p => p.Id.ToString() == matricule.Trim());
            
            if (person == null)
            {
                _logger.LogWarning("Matricule introuvable: {Matricule}", matricule);
                return false;
            }

            // Authentification réussie
            _currentUser = person;
            _isAuthenticated = true;
            _lastActivity = DateTime.UtcNow;
            
            // Démarrer le timer d'inactivité
            StartInactivityTimer();

            // Sauvegarder dans localStorage
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "auth_matricule", matricule);
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "auth_username", person.FullName);

            _logger.LogInformation("Connexion réussie pour: {UserName} (Matricule: {Matricule})", 
                person.FullName, matricule);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la tentative de connexion avec le matricule: {Matricule}", matricule);
            return false;
        }
    }

    public async Task LogoutAsync()
    {
        _logger.LogInformation("Déconnexion de l'utilisateur: {UserName}", _currentUser?.FullName);
        
        // Arrêter le timer d'inactivité
        StopInactivityTimer();
        
        _currentUser = null;
        _isAuthenticated = false;
        
        // Supprimer du localStorage
        await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "auth_matricule");
        await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "auth_username");
    }

    public async Task SetupAutoLogoutOnClose()
    {
        try
        {
            // Ajouter un écouteur d'événement pour la fermeture de l'application
            await _jsRuntime.InvokeVoidAsync("eval", @"
                window.addEventListener('beforeunload', function() {
                    // Supprimer les données d'authentification lors de la fermeture
                    localStorage.removeItem('auth_matricule');
                    localStorage.removeItem('auth_username');
                });
                
                // Également pour les événements de déconnexion du navigateur
                window.addEventListener('unload', function() {
                    localStorage.removeItem('auth_matricule');
                    localStorage.removeItem('auth_username');
                });
                
                // Pour les applications mobiles ou PWA
                document.addEventListener('visibilitychange', function() {
                    if (document.visibilityState === 'hidden') {
                        // Optionnel: déconnexion après un délai d'inactivité
                        setTimeout(function() {
                            if (document.visibilityState === 'hidden') {
                                localStorage.removeItem('auth_matricule');
                                localStorage.removeItem('auth_username');
                            }
                        }, 300000); // 5 minutes d'inactivité
                    }
                });
            ");
            
            _logger.LogInformation("Déconnexion automatique configurée pour la fermeture de l'application");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la configuration de la déconnexion automatique");
        }
    }

    // Méthodes pour la gestion de l'inactivité
    public void UpdateActivity()
    {
        _lastActivity = DateTime.UtcNow;
        _logger.LogDebug("🔄 Activité utilisateur mise à jour: {LastActivity}", _lastActivity);
    }

    public void StartInactivityTimer()
    {
        if (_isAuthenticated)
        {
            _inactivityTimer?.Dispose();
            _inactivityTimer = new Timer(CheckInactivity, null, _inactivityTimeout, _inactivityTimeout);
            _logger.LogInformation("⏰ Timer d'inactivité démarré - Déconnexion après {Minutes} minutes", _inactivityTimeout.TotalMinutes);
        }
    }

    public void StopInactivityTimer()
    {
        _inactivityTimer?.Dispose();
        _inactivityTimer = null;
        _logger.LogInformation("⏹️ Timer d'inactivité arrêté");
    }

    private async void CheckInactivity(object? state)
    {
        var timeSinceLastActivity = DateTime.UtcNow - _lastActivity;
        
        if (timeSinceLastActivity >= _inactivityTimeout)
        {
            _logger.LogWarning("⏰ Déconnexion automatique - Inactivité de {Minutes} minutes", timeSinceLastActivity.TotalMinutes);
            await LogoutAsync();
        }
    }

    public void Dispose()
    {
        _inactivityTimer?.Dispose();
    }
}
