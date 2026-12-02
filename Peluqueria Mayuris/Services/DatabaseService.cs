using Peluqueria_Mayuris.Models;
using SQLite;

namespace Peluqueria_Mayuris.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _db;

        private async Task InitAsync()
        {
            if (_db != null) return;

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "peluqueria_mayuris.db3");
            _db = new SQLiteAsyncConnection(dbPath);
            await _db.CreateTableAsync<Cita>();
        }

        public async Task<List<Cita>> ObtenerCitasAsync()
        {
            await InitAsync();
            return await _db!.Table<Cita>().OrderBy(c => c.FechaHoraInicio).ToListAsync();
        }

        public async Task<int> GuardarCitaAsync(Cita cita)
        {
            await InitAsync();
            return await _db!.InsertAsync(cita);
        }

        public async Task<int> EliminarCitaAsync(Cita cita)
        {
            await InitAsync();
            return await _db!.DeleteAsync(cita);
        }
    }
}