using Microsoft.EntityFrameworkCore;

namespace EduAdminSystem.Data
{
    public class AppDbContextFactory
    {
        public AppDbContext CreateDbContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=EduAdminDb;Trusted_Connection=True;TrustServerCertificate=True;",
                sqlOptions => sqlOptions.EnableRetryOnFailure(5, System.TimeSpan.FromSeconds(10), null));

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}