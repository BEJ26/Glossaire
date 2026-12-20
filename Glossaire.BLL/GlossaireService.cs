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
        public Terme? ObtenirParId(int id)
        {
            return _repo.ObtenirParId(id);
        }
        public void Modifier(Terme terme)
        {
            if (string.IsNullOrWhiteSpace(terme.TexteFr) || string.IsNullOrWhiteSpace(terme.TexteEn))
            {
                throw new ValidationException("Les termes français et anglais sont obligatoires.");
            }

            if (string.IsNullOrWhiteSpace(terme.DefinitionFr))
            {
                throw new ValidationException("La définition française est obligatoire.");
            }

            if (terme.CategorieId <= 0)
            {
                throw new ValidationException("Choisissez une catégorie.");
            }

            var termeExistant = _repo.ObtenirParId(terme.Id);

            if (termeExistant == null)
            {
                throw new ValidationException("Le terme est introuvable.");
            }

            terme.TexteFr = terme.TexteFr.Trim();
            terme.TexteEn = terme.TexteEn.Trim();
            terme.DefinitionFr = terme.DefinitionFr.Trim();

            bool texteModifie = !termeExistant.TexteFr.Trim().Equals(terme.TexteFr, StringComparison.OrdinalIgnoreCase) || !termeExistant.TexteEn.Trim().Equals(terme.TexteEn, StringComparison.OrdinalIgnoreCase);

            if (texteModifie && _repo.Existe(terme.TexteFr, terme.TexteEn))
            {
                throw new ValidationException("Ce terme existe déjà.");
            }

            termeExistant.TexteFr = terme.TexteFr;
            termeExistant.TexteEn = terme.TexteEn;
            termeExistant.DefinitionFr = terme.DefinitionFr;
            termeExistant.DefinitionEn = terme.DefinitionEn;
            termeExistant.CategorieId = terme.CategorieId;

            _repo.Modifier(termeExistant);
        }
        public void Supprimer(int id)
        {
            var terme = _repo.ObtenirParId(id);

            if (terme == null)
            {
                throw new ValidationException("Le terme est introuvable.");
            }

            _repo.Supprimer(id);
        }
    }
}