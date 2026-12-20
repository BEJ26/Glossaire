namespace Glossaire.BLL
{
    public interface IAssistantService
    {
        Task<TermeSuggere?> ProposerAsync(
            string terme,
            string langue,
            CancellationToken ct = default
        );
    }
}