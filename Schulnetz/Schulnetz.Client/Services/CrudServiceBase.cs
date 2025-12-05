// Services/CrudServiceBase.cs
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Schulnetz.Client.Services
{
    /// <summary>
    /// Generische HttpClient-Implementierung für CRUD-Operationen.
    /// Alle konkreten Services erben von dieser Klasse
    /// und geben lediglich den Endpunkt an (z.B. "api/departments").
    /// </summary>
    /// <typeparam name="T">DTO-Typ.</typeparam>
    public abstract class CrudServiceBase<T> : ICrudService<T>
    {
        private readonly HttpClient _httpClient;
        private readonly string _endpoint;

        protected CrudServiceBase(HttpClient httpClient, string endpoint)
        {
            _httpClient = httpClient;
            _endpoint = endpoint.TrimEnd('/');
        }

        public async Task<List<T>> GetAllAsync()
        {
            List<T>? list = await _httpClient.GetFromJsonAsync<List<T>>(_endpoint);
            if (list == null)
            {
                return new List<T>();
            }

            return list;
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            T? entity = await _httpClient.GetFromJsonAsync<T>($"{_endpoint}/{id}");
            return entity;
        }

        public async Task<T> CreateAsync(T item)
        {
            HttpResponseMessage response = await _httpClient.PostAsJsonAsync(_endpoint, item);
            response.EnsureSuccessStatusCode();

            T? created = await response.Content.ReadFromJsonAsync<T>();
            if (created == null)
            {
                throw new InvalidOperationException("Server hat kein Objekt zurückgegeben.");
            }

            return created;
        }

        public async Task UpdateAsync(int id, T item)
        {
            HttpResponseMessage response = await _httpClient.PutAsJsonAsync($"{_endpoint}/{id}", item);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteAsync(int id)
        {
            HttpResponseMessage response = await _httpClient.DeleteAsync($"{_endpoint}/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
