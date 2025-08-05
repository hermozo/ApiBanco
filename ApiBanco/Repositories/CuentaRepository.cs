using ApiBanco.Models;
using Dapper;

namespace ApiBanco.Repositories
{
    public class CuentaRepository
    {
        private readonly DbConnectionFactory _factory;
        public CuentaRepository(DbConnectionFactory factory) => _factory = factory;

        public async Task<int> AddCuentaAsync(Cuenta cuenta)
        {
            using var connection = _factory.CreateConnection();
            var sql = "INSERT INTO Cuentas (ClienteId, Saldo) VALUES (@ClienteId, @Saldo); SELECT CAST(SCOPE_IDENTITY() as int);";
            return await connection.QuerySingleAsync<int>(sql, cuenta);
        }

        public async Task<bool> AbonarAsync(int cuentaId, decimal monto)
        {
            using var connection = _factory.CreateConnection();
            var sql = "UPDATE Cuentas SET Saldo = Saldo + @monto WHERE Id = @cuentaId";
            return await connection.ExecuteAsync(sql, new { cuentaId, monto }) > 0;
        }

        public async Task<bool> RetirarAsync(int cuentaId, decimal monto)
        {
            using var connection = _factory.CreateConnection();
            var cuenta = await connection.QuerySingleOrDefaultAsync<Cuenta>("SELECT * FROM Cuentas WHERE Id = @cuentaId", new { cuentaId });
            if (cuenta == null || cuenta.Saldo < monto) return false;

            var sql = "UPDATE Cuentas SET Saldo = Saldo - @monto WHERE Id = @cuentaId";
            return await connection.ExecuteAsync(sql, new { cuentaId, monto }) > 0;
        }

        public async Task<Cuenta> GetCuentaAsync(int cuentaId)
        {
            using var connection = _factory.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<Cuenta>("SELECT * FROM Cuentas WHERE Id = @cuentaId", new { cuentaId });
        }


    }
}
