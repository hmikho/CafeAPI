using CafeAPI.Models;
using CafeAPI.Repositories.IRepositories;
using CafeAPI.Services.IServices;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CafeAPI.Services
{
    public class TableService : ITableService
    {
        private readonly ITableRepository _repo;

        public TableService(ITableRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Table>> GetAllTablesAsync() =>
            await _repo.GetAllAsync();

        public async Task<Table?> GetTableByIdAsync(int id) =>
            await _repo.GetByIdAsync(id);

        public async Task<Table> CreateTableAsync(Table table)
        {
            await _repo.AddAsync(table);
            return table;
        }

        public async Task<Table> UpdateTableAsync(Table table)
        {
            await _repo.UpdateAsync(table);
            return table;
        }

        public async Task DeleteTableAsync(int id)
        {
            var table = await _repo.GetByIdAsync(id);
            if (table != null)
            {
                await _repo.DeleteAsync(table);
            }
        }
    }
}



