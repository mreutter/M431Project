// Services/ICrudService.cs
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Schulnetz.Client.Services
{
    /// <summary>
    /// Einfache generische CRUD-Schnittstelle.
    /// T = DTO-Klasse (z.B. DepartmentDto).
    /// </summary>
    /// <typeparam name="T">Typ des DTOs.</typeparam>
    public interface ICrudService<T>
    {
        Task<List<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<T> CreateAsync(T item);
        Task UpdateAsync(int id, T item);
        Task DeleteAsync(int id);
    }
}
