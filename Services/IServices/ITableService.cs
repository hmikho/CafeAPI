using CafeAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CafeAPI.Services.IServices
{
    public interface ITableService
    {
        Task<List<Table>> GetAllTablesAsync();
        Task<Table?> GetTableByIdAsync(int id);
        Task<Table> CreateTableAsync(Table table);
        Task<Table> UpdateTableAsync(Table table);
        Task DeleteTableAsync(int id);
    }
    
}
