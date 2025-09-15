// Declaration.Web/Services/AdminSessionService.cs
using Declaration.Web.ApiClient;

namespace Declaration.Web.Services;

public interface IAdminSessionService
{
    bool IsLoggedIn { get; }
    PersonDto? CurrentUser { get; }
    void Login(PersonDto user);
    void Logout();
    event Action? OnSessionChanged;
}

public class AdminSessionService : IAdminSessionService
{
    private bool _isLoggedIn = false;
    private PersonDto? _currentUser = null;

    public bool IsLoggedIn => _isLoggedIn;
    public PersonDto? CurrentUser => _currentUser;

    public event Action? OnSessionChanged;

    public void Login(PersonDto user)
    {
        _isLoggedIn = true;
        _currentUser = user;
        OnSessionChanged?.Invoke();
    }

    public void Logout()
    {
        _isLoggedIn = false;
        _currentUser = null;
        OnSessionChanged?.Invoke();
    }
}
