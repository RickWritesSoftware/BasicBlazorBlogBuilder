using Microsoft.JSInterop;

namespace BlogEngine.Client.Services;

public class DarkModeService : IAsyncDisposable
{
    private IJSRuntime? _jsRuntime;
    private bool _isDarkMode;
    private bool _isInitialized;

    public event Action? OnChange;

    // This will be called by DI when IJSRuntime is available
    public void SetJSRuntime(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public bool IsDarkMode
    {
        get => _isDarkMode;
        private set
        {
            if (_isDarkMode != value)
            {
                _isDarkMode = value;
                OnChange?.Invoke();
            }
        }
    }

    public async Task InitializeAsync(IJSRuntime? jsRuntime = null)
    {
        if (jsRuntime != null)
        {
            _jsRuntime = jsRuntime;
        }

        if (_isInitialized || _jsRuntime == null)
            return;

        try
        {
            var storedValue = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", "darkMode");
            _isDarkMode = storedValue == "true";
            _isInitialized = true;
        }
        catch (InvalidOperationException)
        {
            // JS Interop not available during pre-rendering, use default
            _isInitialized = true;
        }
        catch (JSDisconnectedException)
        {
            // Client disconnected, ignore
            _isInitialized = true;
        }
    }

    public async Task ToggleDarkModeAsync()
    {
        IsDarkMode = !_isDarkMode;
        
        if (_jsRuntime != null)
        {
            try
            {
                await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "darkMode", _isDarkMode.ToString().ToLower());
            }
            catch (InvalidOperationException)
            {
                // JS Interop not available during pre-rendering
            }
            catch (JSDisconnectedException)
            {
                // Client disconnected, ignore
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        OnChange = null;
        await Task.CompletedTask;
    }
}