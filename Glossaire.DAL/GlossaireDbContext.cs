using Microsoft.EntityFrameworkCore;
using Glossaire.DAL.Entities;

namespace Glossaire.DAL
{
    public class GlossaireDbContext : DbContext
    {
        public GlossaireDbContext(DbContextOptions<GlossaireDbContext> options) : base(options) { }

        public DbSet<Terme> Termes => Set<Terme>();
        public DbSet<Categorie> Categories => Set<Categorie>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            // Pas de doublon (français + anglais) et pas de catégorie en double
            mb.Entity<Terme>().HasIndex(t => new { t.TexteFr, t.TexteEn }).IsUnique();
            mb.Entity<Categorie>().HasIndex(c => c.Nom).IsUnique();

            // Catégories de départ
            mb.Entity<Categorie>().HasData(
                new Categorie { Id = 1, Nom = "Programmation" },
                new Categorie { Id = 2, Nom = "Bases de données" },
                new Categorie { Id = 3, Nom = "Réseaux" },
                new Categorie { Id = 4, Nom = "Intelligence artificielle" });
        }
    }
}
