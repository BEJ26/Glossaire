using Glossaire.DAL.Entities;
using Glossaire.DAL.Repositories;

namespace Glossaire.BLL
{
    public class GlossaireService
    {
        private readonly ITermeRepository _repo;
        private readonly ICategorieRepository _categorieRepo;

        public GlossaireService(ITermeRepository repo, ICategorieRepository categorieRepo)
        {
            _repo = repo;
            _categorieRepo = categorieRepo;
        }
        public List<Terme> Rechercher(string texte, int categorieId = 0)
        {
            return _repo.Rechercher(texte ?? "", categorieId);
        }
        public void Ajouter(Terme terme)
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
            if (_repo.Existe(terme.TexteFr, terme.TexteEn))
            {
                throw new ValidationException("Ce terme existe déjà.");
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
        public void AjouterCategorie(string nom)
        {
            if (string.IsNullOrWhiteSpace(nom))
            {
                throw new ValidationException("Le nom de la catégorie est obligatoire.");
            }
            nom = nom.Trim();
            if (nom.Length > 100)
            {
                throw new ValidationException("Le nom ne peut pas dépasser 100 caractères.");
            }
            if (_categorieRepo.Existe(nom))
            {
                throw new ValidationException("Cette catégorie existe déjà.");
            }
            Categorie categorie = new Categorie
            {
                Nom = nom
            };
            _categorieRepo.Ajouter(categorie);
        }
        public void ModifierCategorie(int id, string nom)
        {
            if (string.IsNullOrWhiteSpace(nom))
            {
                throw new ValidationException("Le nom de la catégorie est obligatoire.");
            }
            nom = nom.Trim();
            if (nom.Length > 100)
            {
                throw new ValidationException("Le nom ne peut pas dépasser 100 caractères.");
            }
            var categorie = _categorieRepo.ObtenirParId(id);
            if (categorie == null)
            {
                throw new ValidationException("La catégorie est introuvable.");
            }
            if (!categorie.Nom.Equals(nom, StringComparison.OrdinalIgnoreCase)
                && _categorieRepo.Existe(nom))
            {
                throw new ValidationException("Cette catégorie existe déjà.");
            }
            categorie.Nom = nom;
            _categorieRepo.Modifier(categorie);
        }
        public void SupprimerCategorie(int id)
        {
            var categorie = _categorieRepo.ObtenirParId(id);
            if (categorie == null)
            {
                throw new ValidationException("La catégorie est introuvable.");
            }
            if (_categorieRepo.ContientTermes(id))
            {
                throw new ValidationException("Impossible de supprimer une catégorie contenant des termes.");
            }
            _categorieRepo.Supprimer(id);
        }
        public List<Terme> RechercherPage(string texte,int categorieId,int page,int taillePage)
        {
            return _repo.RechercherPage(texte, categorieId, page, taillePage);
        }
        public int Compter(string texte, int categorieId)
        {
            return _repo.Compter(texte, categorieId);
        }
    }
}