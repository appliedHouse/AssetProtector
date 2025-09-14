using SQLite;
using System.IO;
using System.Net.Http.Json;

namespace AssetProtector.Services
{
    public class DatabaseService
    {
        private readonly string _dbPath;
        private SQLiteAsyncConnection _connection;

        public DatabaseService()
        {
            _dbPath = Path.Combine(FileSystem.AppDataDirectory, "myapp.db3");
        }

        public async Task InitializeAsync()
        {
            if (_connection == null)
                _connection = new SQLiteAsyncConnection(_dbPath);

            // Create tables if not exist
            await _connection.CreateTableAsync<User>();
            await _connection.CreateTableAsync<Product>();
        }

        public SQLiteAsyncConnection GetConnection() => _connection;
    }
}
