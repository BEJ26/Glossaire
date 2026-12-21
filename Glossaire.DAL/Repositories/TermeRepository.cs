using Glossaire.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace Glossaire.DAL.Repositories
{
    public class TermeRepository : ITermeRepository
    {
        private readonly GlossaireDbContext _db;

        public TermeRepository(GlossaireDbContext db)
        {
            _db = db;
        }

        public List<Terme> Rechercher(string texte, int categorieId = 0)
        {
            texte = texte.Trim().ToLower();
            var requete = _db.Termes.Include(t => t.Categorie).AsQueryable();
            if (!string.IsNullOrWhiteSpace(texte))
            {
                requete = requete.Where(t => t.TexteFr.ToLower().Contains(texte) || t.TexteEn.ToLower().Contains(texte));
            }
            if (categorieId > 0)
            {
                requete = requete.Where(t => t.CategorieId == categorieId);
            }
            return requete.OrderBy(t => t.TexteFr).ToList();
        }
        public Terme? ObtenirParId(int id)
        {
            return _db.Termes.Include(t => t.Categorie).FirstOrDefault(t => t.Id == id);
        }
        public bool Existe(string fr, string en)
        {
            return _db.Termes.Any(t => t.TexteFr.ToLower() == fr.Trim().ToLower() && t.TexteEn.ToLower() == en.Trim().ToLower());
        }
        public void Ajouter(Terme terme)
        {
            _db.Termes.Add(terme);
            _db.SaveChanges();
        }
        public void Modifier(Terme terme)
        {
            _db.Termes.Update(terme);
            _db.SaveChanges();
        }
        public void Supprimer(int id)
        {
            var terme = _db.Termes.Find(id);
            if (terme != null)
            {
                _db.Termes.Remove(terme);
                _db.SaveChanges();
            }
        }
        public List<Terme> RechercherPage(string texte,int categorieId,int page,int taillePage)
        {
            texte = texte.Trim().ToLower();
            var requete = _db.Termes.Include(t => t.Categorie).AsQueryable();

            if (!string.IsNullOrWhiteSpace(texte))
            {
                requete = requete.Where(t => t.TexteFr.ToLower().Contains(texte) || t.TexteEn.ToLower().Contains(texte));
            }
            if (categorieId > 0)
            {
                requete = requete.Where(t => t.CategorieId == categorieId);
            }
            return requete.OrderBy(t => t.TexteFr).Skip((page - 1) * taillePage).Take(taillePage).ToList();
        }
        public int Compter(string texte, int categorieId)
        {
            texte = texte.Trim().ToLower();
            var requete = _db.Termes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(texte))
            {
                requete = requete.Where(t => t.TexteFr.ToLower().Contains(texte) || t.TexteEn.ToLower().Contains(texte));
            }
            if (categorieId > 0)
            {
                requete = requete.Where(t => t.CategorieId == categorieId);
            }
            return requete.Count();
        }
    }
}