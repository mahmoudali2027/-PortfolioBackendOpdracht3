using Microsoft.EntityFrameworkCore;
using PortfolioApi.Models;

namespace PortfolioApi.Data;

// Een eigen context houdt de PostgreSQL-migraties los van de bestaande SQL Server-migraties.
public class PostgreSqlPortfolioDbContext : PortfolioDbContext
{
    public PostgreSqlPortfolioDbContext(DbContextOptions<PostgreSqlPortfolioDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Bewaar de datum/tijd zoals SQL Server datetime2, ook bij JSON met een UTC-markering.
        modelBuilder.Entity<Project>().Property(p => p.Datum)
            .HasColumnType("timestamp without time zone")
            .HasConversion(
                value => DateTime.SpecifyKind(value, DateTimeKind.Unspecified),
                value => DateTime.SpecifyKind(value, DateTimeKind.Unspecified));

        modelBuilder.Entity<Blogpost>().Property(b => b.Publicatiedatum)
            .HasColumnType("timestamp without time zone")
            .HasConversion(
                value => DateTime.SpecifyKind(value, DateTimeKind.Unspecified),
                value => DateTime.SpecifyKind(value, DateTimeKind.Unspecified));
    }
}
