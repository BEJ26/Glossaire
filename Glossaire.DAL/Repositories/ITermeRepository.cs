using Glossaire.DAL.Entities;

namespace Glossaire.DAL.Repositories
{
    public interface ITermeRepository
    {
        List<Terme> Rechercher(string texte, int categorieId = 0);
        Terme? ObtenirParId(int id);
        List<Terme> RechercherPage(string texte, int categorieId, int page, int taillePage);
        
        int Compter(string texte, int categorieId);
        bool Existe(string fr, string en);
        void Ajouter(Terme terme);
        void Modifier(Terme terme);
        void Supprimer(int id);
    }
}