using Glossaire.DAL.Entities;

namespace Glossaire.DAL.Repositories
{
    public interface ICategorieRepository
    {
        List<Categorie> ObtenirToutes();
        Categorie? ObtenirParId(int id);
        bool Existe(string nom);
        void Ajouter(Categorie categorie);
        void Modifier(Categorie categorie);
        void Supprimer(int id);
        bool ContientTermes(int id);
    }
}