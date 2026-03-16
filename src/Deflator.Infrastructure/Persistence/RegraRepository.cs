using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Deflator.Domain.Entities;

namespace Deflator.Infrastructure.Persistence
{
    public class RegraRepository
    {
        private readonly string _connectionString;

        public RegraRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("Default");
        }

        public async Task<List<RegraDeflacao>> BuscarAtivas()
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
                SELECT
                    Id,
                    SiglaLoja,
                    ModeloReceita,
                    CategoriaVeiculo,
                    PercentualDeflacao
                FROM RegrasDeflacao
                WHERE DataInativacao IS NULL";

            var result = await conn.QueryAsync<RegraDeflacao>(sql);

            return result.ToList();
        }
    }
}