using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Testcontainers.MsSql;

using Foundry.Infrastructure.Persistence;

namespace Foundry.IntegrationTests.Fixtures
{
    public class SqlServerFixture : IAsyncLifetime
    {
        private readonly MsSqlContainer _sqlContainer;
        public string ConnectionString => _sqlContainer.GetConnectionString();

        public SqlServerFixture()
        {
            _sqlContainer = new MsSqlBuilder(
                "mcr.microsoft.com/mssql/server:2022-CU14-ubuntu-22.04")
                    .Build();
        }

        public async Task InitializeAsync()
        {
            await _sqlContainer.StartAsync();
        }

        public async Task DisposeAsync()
        {
            await _sqlContainer.DisposeAsync();
        }

        public string GetConnectionString(string databaseName)
        {
            var builder = new SqlConnectionStringBuilder(ConnectionString)
            {
                InitialCatalog = databaseName
            };
            return builder.ConnectionString;
        }

        public FoundryDbContext CreateDbContext(string databaseName)
        {
            var options = new DbContextOptionsBuilder<FoundryDbContext>()
                .UseSqlServer(GetConnectionString(databaseName))
                .Options;
            return new FoundryDbContext(options);
        }
    }
}
