using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PortfolioApi.Data;

// Alleen voor het genereren van PostgreSQL-migraties. Dit maakt geen databaseverbinding.
public class PostgreSqlPortfolioDbContextFactory
    : IDesignTimeDbContextFactory<PostgreSqlPortfolioDbContext>
{
    public PostgreSqlPortfolioDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<PostgreSqlPortfolioDbContext>()
            .UseNpgsql(
                "Host=localhost;Database=portfolio_opdracht6;Username=portfolio",
                postgres => postgres.SetPostgresVersion(17, 0))
            .Options;

        return new PostgreSqlPortfolioDbContext(options);
    }
}
