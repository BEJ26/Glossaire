using Glossaire.DAL.Entities;

namespace Glossaire.DAL.Repositories
{
    public interface ITermeRepository
    {
        List<Terme> Rechercher(string texte);

        Terme? ObtenirParId(int id);

        bool Existe(string fr, string en);

        void Ajouter(Terme terme);

        void Modifier(Terme terme);

        void Supprimer(int id);
    }
}