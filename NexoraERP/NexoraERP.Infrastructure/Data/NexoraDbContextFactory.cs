using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace NexoraERP.Infrastructure.Data;

public class NexoraDbContextFactory : IDesignTimeDbContextFactory<NexoraDbContext>
{
    public NexoraDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<NexoraDbContext>();

        optionsBuilder.UseSqlServer(
            "Server=HASAAN\\SQLEXPRESS;Database=NexoraERPDb;Trusted_Connection=True;TrustServerCertificate=True;");

        return new NexoraDbContext(optionsBuilder.Options);
    }
}