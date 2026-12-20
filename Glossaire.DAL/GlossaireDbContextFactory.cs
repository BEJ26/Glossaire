using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Glossaire.DAL
{
    public class GlossaireDbContextFactory : IDesignTimeDbContextFactory<GlossaireDbContext>
    {
        public GlossaireDbContext CreateDbContext(string[] args)
        {
            string chemin = Directory.GetCurrentDirectory();

            if (!File.Exists(Path.Combine(chemin, "appsettings.json")))
            {
                chemin = Path.Combine(chemin, "Glossaire.UI");
            }

            var configuration = new ConfigurationBuilder()
                .SetBasePath(chemin)
                .AddJsonFile("appsettings.json")
                .Build();

            string connectionString = configuration.GetConnectionString("Default")!;

            var options = new DbContextOptionsBuilder<GlossaireDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            return new GlossaireDbContext(options);
        }
    }
}