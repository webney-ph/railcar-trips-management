namespace RailCar.Web.Services;

public class ThemeService
{
    private bool _isDarkMode = false;
    
    public event Action? OnThemeChanged;

    public bool IsDarkMode => _isDarkMode;

    public void ToggleTheme()
    {
        _isDarkMode = !_isDarkMode;
        OnThemeChanged?.Invoke();
    }

    public string GetThemeClass()
    {
        return _isDarkMode ? "dark" : "";
    }
}
