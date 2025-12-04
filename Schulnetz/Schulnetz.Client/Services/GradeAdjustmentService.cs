// Services/GradeAdjustmentService.cs
// Service fuer Antraege zur Zeugnisnoten-Anpassung (Modulnoten).
// Basiert auf dem generischen CrudServiceBase<T>, ergaenzt aber
// zusaetzliche Fachfunktionen wie Freigabe/Ablehnung und Filter.

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Schulnetz.Client.Dtos.GradeAdjustments;

namespace Schulnetz.Client.Services
{
    /// <summary>
    /// Service fuer alle Operationen rund um Zeugnisnoten-Anpassungen.
    /// Lehrpersonen koennen neue Antraege erfassen, Prorektor:innen koennen
    /// diese pruefen, freigeben oder ablehnen.
    /// </summary>
    public class GradeAdjustmentService : CrudServiceBase<GradeAdjustmentRequestDto>
    {
        /// <summary>
        /// Interner HttpClient fuer zusaetzliche Requests,
        /// die ueber die Standard-CRUD-Operationen hinausgehen.
        /// </summary>
        private readonly HttpClient httpClient;

        /// <summary>
        /// Basis-Endpunkt der API fuer diese Ressource.
        /// Beispiel: "api/gradeadjustments"
        /// </summary>
        private readonly string endpoint;

        /// <summary>
        /// Konstruktor, der den HttpClient vom DI-Container erhaelt
        /// und den Basis-Endpunkt setzt.
        /// </summary>
        /// <param name="httpClient">HttpClient, der auf das Backend zeigt.</param>
        public GradeAdjustmentService(HttpClient httpClient)
            : base(httpClient, "api/gradeadjustments")
        {
            this.httpClient = httpClient;
            this.endpoint = "api/gradeadjustments";
        }

        // --------------------------------------------------------------------
        // Zusätzliche Methoden, die ueber die normalen CRUD-Operationen hinausgehen
        // --------------------------------------------------------------------

        /// <summary>
        /// Liefert alle Antraege, die von einer bestimmten Lehrperson
        /// erfasst wurden. Damit kann die Lehrperson ihre eigenen Antraege
        /// im Frontend darstellen.
        /// </summary>
        /// <param name="teacherId">Id der Lehrperson.</param>
        /// <returns>Liste der Antraege dieser Lehrperson.</returns>
        public async Task<List<GradeAdjustmentRequestDto>> GetByTeacherAsync(int teacherId)
        {
            List<GradeAdjustmentRequestDto>? result =
                await httpClient.GetFromJsonAsync<List<GradeAdjustmentRequestDto>>(
                    endpoint + "/by-teacher/" + teacherId);

            if (result == null)
            {
                return new List<GradeAdjustmentRequestDto>();
            }

            return result;
        }

        /// <summary>
        /// Liefert alle Antraege, die einer bestimmten Prorektorin /
        /// einem bestimmten Prorektor zugeordnet sind.
        /// Damit koennen im Frontend alle "offenen Aufgaben" angezeigt werden.
        /// </summary>
        /// <param name="vicePrincipalId">Id der Prorektorin / des Prorektors.</param>
        /// <returns>Liste der Antraege fuer diese Person.</returns>
        public async Task<List<GradeAdjustmentRequestDto>> GetForVicePrincipalAsync(int vicePrincipalId)
        {
            List<GradeAdjustmentRequestDto>? result =
                await httpClient.GetFromJsonAsync<List<GradeAdjustmentRequestDto>>(
                    endpoint + "/for-viceprincipal/" + vicePrincipalId);

            if (result == null)
            {
                return new List<GradeAdjustmentRequestDto>();
            }

            return result;
        }

        /// <summary>
        /// Prorektor:in gibt einen Antrag frei.
        /// Der Status wird auf "Approved" gesetzt. Optional kann
        /// eine Rueckmeldung an die Lehrperson mitgegeben werden.
        /// </summary>
        /// <param name="id">Id des Antrags.</param>
        /// <param name="comment">
        /// Optionaler Kommentar der Prorektorin / des Prorektors
        /// fuer die Lehrperson.
        /// </param>
        public async Task ApproveAsync(int id, string? comment)
        {
            // Einfaches Payload-Objekt mit Kommentar; kann vom Backend
            // fuer Logging oder Rueckmeldung verwendet werden.
            object payload = new
            {
                Comment = comment
            };

            HttpResponseMessage response =
                await httpClient.PostAsJsonAsync(
                    endpoint + "/" + id + "/approve",
                    payload);

            response.EnsureSuccessStatusCode();
        }

        /// <summary>
        /// Prorektor:in lehnt einen Antrag ab.
        /// Der Status wird auf "Rejected" gesetzt. Optional kann
        /// eine Begruendung an die Lehrperson mitgegeben werden.
        /// </summary>
        /// <param name="id">Id des Antrags.</param>
        /// <param name="comment">
        /// Optionaler Kommentar, warum der Antrag abgelehnt wurde.
        /// </param>
        public async Task RejectAsync(int id, string? comment)
        {
            object payload = new
            {
                Comment = comment
            };

            HttpResponseMessage response =
                await httpClient.PostAsJsonAsync(
                    endpoint + "/" + id + "/reject",
                    payload);

            response.EnsureSuccessStatusCode();
        }

        /// <summary>
        /// Hilfsmethode: Holt einen einzelnen Antrag oder wirft eine Exception,
        /// falls der Server nichts zurueckliefert. Praktisch fuer Stellen im
        /// Frontend, wo ein Null-Wert keinen Sinn macht.
        /// </summary>
        /// <param name="id">Id des gesuchten Antrags.</param>
        /// <returns>Gefundener Antrag.</returns>
        /// <exception cref="InvalidOperationException">
        /// Wird geworfen, wenn kein Antrag gefunden wurde.
        /// </exception>
        public async Task<GradeAdjustmentRequestDto> GetRequiredByIdAsync(int id)
        {
            GradeAdjustmentRequestDto? item =
                await GetByIdAsync(id);

            if (item == null)
            {
                throw new InvalidOperationException(
                    "Es wurde kein Antrag mit der Id " + id + " gefunden.");
            }

            return item;
        }
    }
}
