using Glossaire.BLL;

namespace Glossaire.Services
{
    public class AssistantSimule : IAssistantService
    {
        private static readonly Dictionary<string, TermeSuggere> Base = new(StringComparer.OrdinalIgnoreCase)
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
                )
            };

        public async Task<TermeSuggere?> ProposerAsync(string terme, string langue, CancellationToken ct = default)
        {
            await Task.Delay(400, ct);
            return Base.TryGetValue(terme.Trim(), out var suggestion) ? suggestion : null;
        }
    }
}