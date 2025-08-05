using ApiBanco.Models;
using Dapper;

namespace ApiBanco.Repositories
{
    public class ClienteRepository
    {
        private readonly DbConnectionFactory _factory;
        public ClienteRepository(DbConnectionFactory factory) => _factory = factory;

        public async Task<int> AddClientAsync(Cliente cliente) {
            using var connection = _factory.CreateConnection();
            var sql = "INSERT INTO Clientes (Nombre, Ci) VALUES (@Nombre, @CI); SELECT CAST(SCOPE_IDENTITY() as int);";
            return await connection.QuerySingleAsync<int>(sql, cliente);
        }

        public async Task<IEnumerable<Cliente>> GetAllAsync()
        {
            using var connection = _factory.CreateConnection();
            return await connection.QueryAsync<Cliente>("SELECT * FROM Clientes");
        }
    }
}
