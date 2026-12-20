using Glossaire.DAL.Entities;
using Glossaire.DAL.Repositories;

namespace Glossaire.BLL
{
    public class GlossaireService
    {
        private readonly ITermeRepository _repo;
        private readonly ICategorieRepository _categorieRepo;

        public GlossaireService(
            ITermeRepository repo,
            ICategorieRepository categorieRepo)
        {
            _repo = repo;
            _categorieRepo = categorieRepo;
        }

        public List<Terme> Rechercher(string texte)
        {
            if (string.IsNullOrWhiteSpace(texte))
            {
                return new List<Terme>();
            }

            return _repo.Rechercher(texte.Trim());
        }

        public void Ajouter(Terme terme)
        {
            if (string.IsNullOrWhiteSpace(terme.TexteFr) ||
                string.IsNullOrWhiteSpace(terme.TexteEn))
            {
                throw new ValidationException(
                    "Les termes français et anglais sont obligatoires.");
            }

            if (string.IsNullOrWhiteSpace(terme.DefinitionFr))
            {
                throw new ValidationException(
                    "La définition française est obligatoire.");
            }

            if (terme.CategorieId <= 0)
            {
                throw new ValidationException(
                    "Choisissez une catégorie.");
            }

            if (_repo.Existe(terme.TexteFr, terme.TexteEn))
            {
                throw new ValidationException(
                    "Ce terme existe déjà.");
            }

            terme.TexteFr = terme.TexteFr.Trim();
            terme.TexteEn = terme.TexteEn.Trim();
            terme.DefinitionFr = terme.DefinitionFr.Trim();

            _repo.Ajouter(terme);
        }
        public List<Categorie> ObtenirCategories()
        {
            return _categorieRepo.ObtenirToutes();
        }
    }
}