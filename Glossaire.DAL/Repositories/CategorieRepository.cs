using Glossaire.DAL.Entities;

namespace Glossaire.DAL.Repositories
{
    public class CategorieRepository : ICategorieRepository
    {
        private readonly GlossaireDbContext _db;

        public CategorieRepository(GlossaireDbContext db)
        {
            _db = db;
        }

        public List<Categorie> ObtenirToutes()
        {
            return _db.Categories.OrderBy(c => c.Nom).ToList();
        }
    }
}