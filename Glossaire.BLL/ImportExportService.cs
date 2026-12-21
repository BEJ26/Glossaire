using Glossaire.DAL.Entities;
using System.Text;

namespace Glossaire.BLL
{
    public class ImportExportService
    {
        private readonly GlossaireService _service;
        public ImportExportService(GlossaireService service)
        {
            _service = service;
        }

        public void ExporterCsv(string chemin)
        {
            var termes = _service.Rechercher("");
            var lignes = new List<string>();

            lignes.Add("TexteFr;TexteEn;DefinitionFr;DefinitionEn;CategorieId;Origine");
            foreach (Terme terme in termes)
            {
                lignes.Add(
                    $"{terme.TexteFr};{terme.TexteEn};" +
                    $"{terme.DefinitionFr};{terme.DefinitionEn};" +
                    $"{terme.CategorieId};{terme.Origine}"
                );
            }

            File.WriteAllLines(chemin, lignes, Encoding.UTF8);
        }
        public int ImporterCsv(string chemin)
        {
            if (!File.Exists(chemin))
            {
                throw new FileNotFoundException("Le fichier CSV est introuvable.");
            }
            string[] lignes = File.ReadAllLines(chemin, Encoding.UTF8);
            int nombreAjoutes = 0;
            foreach (string ligne in lignes.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(ligne))
                {
                    continue;
                }
                string[] colonnes = ligne.Split(';');
                if (colonnes.Length != 6)
                {
                    continue;
                }
                if (!int.TryParse(colonnes[4], out int categorieId))
                {
                    continue;
                }
                Terme terme = new Terme
                {
                    TexteFr = colonnes[0],
                    TexteEn = colonnes[1],
                    DefinitionFr = colonnes[2],
                    DefinitionEn = colonnes[3],
                    CategorieId = categorieId,
                    Origine = colonnes[5]
                };
                try
                {
                    _service.Ajouter(terme);
                    nombreAjoutes++;
                }
                catch (ValidationException)
                {
                    continue;
                }
            }
            return nombreAjoutes;
        }
    }
}