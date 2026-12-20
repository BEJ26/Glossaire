using Glossaire.DAL.Entities;

namespace Glossaire.DAL.Repositories
{
    public interface ICategorieRepository
    {
        List<Categorie> ObtenirToutes();
    }
}
