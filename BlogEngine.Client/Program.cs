using BlogEngine.Client.Interfaces;
using BlogEngine.Client.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.Authorization;
using MudBlazor;
using MudBlazor.Services;
using BlogEngine.Client.Identity;

namespace BlogEngine.Client
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);

            builder.Services.AddHttpClient("Api", client => client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress));
            builder.Services.AddTransient<IBlogDataService, BlogDataServiceWebClientAccess>();
            builder.Services.AddMudServices();
            builder.Services.AddMudMarkdownServices();
            builder.Services.AddAuthorizationCore();
            builder.Services.AddCascadingAuthenticationState();
            builder.Services.AddScoped<AuthenticationStateProvider, PersistentAuthenticationStateProvider>();
            builder.Services.AddSingleton<DarkModeService>();

            await builder.Build().RunAsync();
        }
    }
}
