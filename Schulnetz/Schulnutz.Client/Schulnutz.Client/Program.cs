using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Schulnetz.Client.Auth;
using Schulnetz.Client.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Schulnetz.Client;
using Schulnetz.Client.Auth;
using Schulnetz.Client.Services;
namespace Schulnutz.Client
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            


            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            // =========================
            // Backend Base URL (WICHTIG)
            // =========================

            builder.Services.AddScoped(sp =>
            {
                var backendBaseUrl = "https://localhost:7297/";
                var handler = sp.GetRequiredService<AuthorizedHandler>();
                handler.InnerHandler = new HttpClientHandler(); // wichtig, damit DelegatingHandler funktioniert

                return new HttpClient(handler)
                {
                    BaseAddress = new Uri(backendBaseUrl)
                };
            });
            builder.Services.AddScoped(sp =>
            {
                var http = new HttpClient { BaseAddress = new Uri("https://localhost:7297/") };
                return http;
            });


            // Der ApiClient (wichtig, weil AverageAdjustRequestApi ihn braucht)
            builder.Services.AddScoped<ApiClient>();

            // API Wrapper registrieren (sonst @inject funktioniert nicht)
            builder.Services.AddScoped<AverageAdjustRequestApi>();
            // DelegatingHandler, der JWT automatisch an Requests anhängt
            builder.Services.AddScoped<AuthorizedHandler>();

            // Token Storage (LocalStorage via JS Interop)
            builder.Services.AddScoped<TokenStorage>();

            // =========================
            // Auth + Authorization
            // =========================
            builder.Services.AddAuthorizationCore();
            builder.Services.AddScoped<AuthenticationStateProvider, JwtAuthStateProvider>();



            // =========================
            // API Services (Wrapper) - HIER ERGÄNZEN:
            // =========================
            builder.Services.AddScoped<AverageAdjustRequestApi>();
            builder.Services.AddScoped<GradeAdjustRequestApi>();
            builder.Services.AddScoped<AuthApi>();
            builder.Services.AddScoped<AverageAdjustRequestApi>();
            builder.Services.AddScoped<GradeAdjustRequestApi>();

            // 
            builder.Services.AddScoped<SubjectExecutionApi>();
            builder.Services.AddScoped<SubjectAttendanceApi>();
            builder.Services.AddScoped<StudentApi>();
            builder.Services.AddScoped<SubjectApi>();

            await builder.Build().RunAsync();


            // =========================
            // API Services (Wrapper)
            // =========================
            builder.Services.AddScoped<AuthApi>();

            await builder.Build().RunAsync();
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

            await builder.Build().RunAsync();
        }
    }
}
