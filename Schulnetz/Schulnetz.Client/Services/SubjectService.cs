// Services/SubjectService.cs
// Service zur Verwaltung aller Module / Fächer (Subject).
// Basiert auf dem generischen CRUD-Service und wird um zusätzliche
// Frontend-spezifische Funktionen erweitert (z. B. ModuleOverview).

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Schulnetz.Client.Dtos;
using Schulnetz.Client.Dtos.GradeAdjustments;

namespace Schulnetz.Client.Services
{
    /// <summary>
    /// Service zur Kommunikation mit den Subject-Endpunkten des Backends.
    /// Subjects entsprechen einzelnen Modulen wie z. B. M293, M117E usw.
    /// </summary>
    public class SubjectService : CrudServiceBase<SubjectDto>
    {
        private readonly HttpClient httpClient;
        private readonly string endpoint;

        /// <summary>
        /// Konstruktor: übernimmt den HttpClient und setzt den API-Endpunkt.
        /// </summary>
        /// <param name="httpClient">HttpClient vom Dependency Injection Container.</param>
        public SubjectService(HttpClient httpClient)
            : base(httpClient, "api/subjects")
        {
            this.httpClient = httpClient;
            this.endpoint = "api/subjects";
        }

        // --------------------------------------------------------------------
        // Zusätzliche Methoden für das Frontend
        // --------------------------------------------------------------------

        /// <summary>
        /// Liefert eine vereinfachte Modulübersicht zurück, welche für
        /// Dropdowns und Auswahlfelder im Prozess der Notenanpassung verwendet wird.
        /// Diese Liste enthält nur ModuleId und Modulname.
        /// </summary>
        /// <returns>Liste von ModuleOverviewDto.</returns>
        public async Task<List<ModuleOverviewDto>> GetModuleOverviewAsync()
        {
            List<ModuleOverviewDto>? result =
                await httpClient.GetFromJsonAsync<List<ModuleOverviewDto>>(
                    endpoint + "/overview");

            if (result == null)
            {
                return new List<ModuleOverviewDto>();
            }

            return result;
        }

        /// <summary>
        /// Liefert alle Module, welche von einer bestimmten Lehrperson unterrichtet werden.
        /// Diese Funktion wird genutzt, um Eingabeformulare automatisch zu filtern.
        /// </summary>
        /// <param name="teacherId">Die Id der Lehrperson.</param>
        /// <returns>Liste der zugehörigen Module.</returns>
        public async Task<List<SubjectDto>> GetByTeacherAsync(int teacherId)
        {
            List<SubjectDto>? result =
                await httpClient.GetFromJsonAsync<List<SubjectDto>>(
                    endpoint + "/byteacher/" + teacherId);

            if (result == null)
            {
                return new List<SubjectDto>();
            }

            return result;
        }

        /// <summary>
        /// Hilfsmethode für Stellen, an denen ein Subject zwingend existieren muss.
        /// Falls das Subject nicht gefunden wird, wird eine verständliche Exception geworfen.
        /// </summary>
        /// <param name="id">Die Id des Subjects.</param>
        /// <returns>Das gefundene Subject.</returns>
        /// <exception cref="InvalidOperationException">
        /// Wird geworfen, wenn kein Modul mit dieser Id existiert.
        /// </exception>
        public async Task<SubjectDto> GetRequiredByIdAsync(int id)
        {
            SubjectDto? item = await GetByIdAsync(id);

            if (item == null)
            {
                throw new InvalidOperationException(
                    "Es wurde kein Modul mit der Id " + id + " gefunden.");
            }

            return item;
        }
    }
}
