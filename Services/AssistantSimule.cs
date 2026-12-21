using Glossaire.BLL;

namespace Glossaire.Services
{
    public class AssistantSimule : IAssistantService
    {
        //Les donnees dans la bd et dans le AI simuler ont ete genere par AI pour faire des tests
        private static readonly Dictionary<string, TermeSuggere> Base =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["tokenization"] = new(
                    "segmentation en jetons",
                    "tokenization",
                    "Découpage d'un texte en unités traitées par un modèle.",
                    "Splitting text into units processed by a model."
                ),

                ["overfitting"] = new(
                    "surapprentissage",
                    "overfitting",
                    "Un modèle apprend trop bien ses données d'entraînement et généralise mal.",
                    "A model fits training data too closely and generalises poorly."
                ),

                ["loop"] = new(
                    "boucle",
                    "loop",
                    "Structure permettant de répéter des instructions.",
                    "Structure used to repeat instructions."
                ),

                ["algorithm"] = new(
                    "algorithme",
                    "algorithm",
                    "Suite d'instructions permettant de résoudre un problème.",
                    "Sequence of instructions used to solve a problem."
                ),

                ["variable"] = new(
                    "variable",
                    "variable",
                    "Emplacement mémoire contenant une valeur.",
                    "Memory location storing a value."
                ),

                ["function"] = new(
                    "fonction",
                    "function",
                    "Bloc de code exécutant une tâche précise.",
                    "Block of code performing a specific task."
                ),

                ["class"] = new(
                    "classe",
                    "class",
                    "Modèle permettant de créer des objets.",
                    "Template used to create objects."
                ),

                ["inheritance"] = new(
                    "héritage",
                    "inheritance",
                    "Mécanisme permettant à une classe de réutiliser les caractéristiques d'une autre.",
                    "Mechanism allowing a class to reuse characteristics of another."
                ),

                ["database"] = new(
                    "base de données",
                    "database",
                    "Ensemble organisé de données.",
                    "Organised collection of data."
                ),

                ["primary key"] = new(
                    "clé primaire",
                    "primary key",
                    "Identifiant unique d'un enregistrement.",
                    "Unique identifier of a record."
                ),

                ["foreign key"] = new(
                    "clé étrangère",
                    "foreign key",
                    "Colonne faisant référence à une clé d'une autre table.",
                    "Column referencing a key in another table."
                ),

                ["join"] = new(
                    "jointure",
                    "join",
                    "Opération combinant des données de plusieurs tables.",
                    "Operation combining data from multiple tables."
                ),

                ["server"] = new(
                    "serveur",
                    "server",
                    "Ordinateur fournissant des services à d'autres appareils.",
                    "Computer providing services to other devices."
                ),

                ["firewall"] = new(
                    "pare-feu",
                    "firewall",
                    "Système contrôlant le trafic réseau.",
                    "System controlling network traffic."
                ),

                ["router"] = new(
                    "routeur",
                    "router",
                    "Appareil dirigeant les données entre réseaux.",
                    "Device directing data between networks."
                ),

                ["machine learning"] = new(
                    "apprentissage automatique",
                    "machine learning",
                    "Technique permettant aux machines d'apprendre à partir de données.",
                    "Technique allowing machines to learn from data."
                ),

                ["neural network"] = new(
                    "réseau neuronal",
                    "neural network",
                    "Modèle informatique inspiré des réseaux de neurones.",
                    "Computational model inspired by neural networks."
                ),

                ["dataset"] = new(
                    "jeu de données",
                    "dataset",
                    "Collection de données utilisée pour une analyse.",
                    "Collection of data used for analysis."
                )
            };
        public async Task<TermeSuggere?> ProposerAsync(string terme,string langue,CancellationToken ct = default)
        {
            await Task.Delay(400, ct);
            terme = terme.Trim();

            if (langue == "en")
            {
                return Base.TryGetValue(terme, out var suggestion) ? suggestion : null;
            }
            if (langue == "fr")
            {
                return Base.Values.FirstOrDefault(t => t.TexteFr.Equals(terme, StringComparison.OrdinalIgnoreCase));
            }
            return null;
        }

    }
}