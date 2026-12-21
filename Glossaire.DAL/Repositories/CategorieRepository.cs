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
        public Categorie? ObtenirParId(int id)
        {
            return _db.Categories.Find(id);
        }
        public bool Existe(string nom)
        {
            return _db.Categories.Any(c => c.Nom.ToLower() == nom.Trim().ToLower());
        }
        public void Ajouter(Categorie categorie)
        {
            _db.Categories.Add(categorie);
            _db.SaveChanges();
        }
        public void Modifier(Categorie categorie)
        {
            _db.Categories.Update(categorie);
            _db.SaveChanges();
        }
        public void Supprimer(int id)
        {
            var categorie = _db.Categories.Find(id);
            if (categorie != null)
            {
                _db.Categories.Remove(categorie);
                _db.SaveChanges();
            }
        }
        public bool ContientTermes(int id)
        {
            return _db.Termes.Any(t => t.CategorieId == id);
        }
    }
}