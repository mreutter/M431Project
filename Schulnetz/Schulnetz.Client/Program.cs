
// Program.cs
// Einstiegspunkt für das Blazor WebAssembly Frontend-Projekt "Schulnetz".
// Hier wird der Host gebaut, der HttpClient konfiguriert und alle Services registriert.

using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Schulnetz.Client.Services;

namespace Schulnetz.Client
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            // Host-Builder für ein Blazor WebAssembly-Projekt erstellen.
            WebAssemblyHostBuilder builder = WebAssemblyHostBuilder.CreateDefault(args);

            // Root-Komponenten registrieren:
            // App = Hauptkomponente
            // HeadOutlet = ermöglicht dynamische Inhalte im <head>-Bereich (Titel usw.)
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            // HttpClient erstellen und Basis-URL setzen.
            // Wenn das Backend im gleichen Host läuft, kann BaseAddress so gesetzt werden.
            HttpClient httpClient = new HttpClient
            {
                BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
            };

            // HttpClient in den DI-Container registrieren,
            // damit er in Komponenten und Services injiziert werden kann.
            builder.Services.AddScoped<HttpClient>(serviceProvider => httpClient);
            //builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });


            // ---------- CRUD-Services für alle Datenbank-Tabellen ----------

            // Stammdaten
            builder.Services.AddScoped<DepartmentService>();
            builder.Services.AddScoped<VicePrincipalService>();
            builder.Services.AddScoped<ClassService>();
            builder.Services.AddScoped<StudentService>();
            builder.Services.AddScoped<SpecialisationService>();
            builder.Services.AddScoped<TeacherService>();

            // Fächer & Schulbetrieb
            builder.Services.AddScoped<SubjectService>();
            builder.Services.AddScoped<SubjectExecutionService>();
            builder.Services.AddScoped<ExamService>();
            builder.Services.AddScoped<SubjectAttendanceService>();
            builder.Services.AddScoped<GradeService>();

            // Authentifizierung (Login, Registrierung, 2FA)
            builder.Services.AddScoped<AuthService>();

            // Host bauen und starten.
            await builder.Build().RunAsync();
        }
    }
}


           