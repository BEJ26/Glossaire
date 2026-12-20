using Glossaire.BLL;
using Microsoft.Extensions.DependencyInjection;

namespace Glossaire.UI
{
    public partial class FrmAssistant : Form
    {
        private readonly IAssistantService _assistant;
        private readonly IServiceProvider _serviceProvider;
        private TermeSuggere? _suggestion;

        public FrmAssistant(
            IAssistantService assistant,
            IServiceProvider serviceProvider)
        {
            InitializeComponent();

            _assistant = assistant;
            _serviceProvider = serviceProvider;

            Langue_ComboBox.Items.Add("Français");
            Langue_ComboBox.Items.Add("Anglais");

            Langue_ComboBox.SelectedIndex = 1;

            btnUtiliser.Enabled = false;
        }

        private async void btnProposer_Click(object sender, EventArgs e)
        {
            string terme = Terme_txt.Text.Trim();

            if (string.IsNullOrWhiteSpace(terme))
            {
                MessageBox.Show("Veuillez entrer un terme.");
                return;
            }

            string langue = Langue_ComboBox.SelectedIndex == 0 ? "fr" : "en";

            btnProposer.Enabled = false;
            btnUtiliser.Enabled = false;
            Resultat_txt.Clear();
            _suggestion = null;

            try
            {
                _suggestion = await _assistant.ProposerAsync(terme, langue);

                if (_suggestion == null)
                {
                    MessageBox.Show("Aucune proposition trouvée.");
                    return;
                }

                Resultat_txt.Text =
                    $"Français : {_suggestion.TexteFr}\r\n\r\n" +
                    $"Anglais : {_suggestion.TexteEn}\r\n\r\n" +
                    $"Définition FR : {_suggestion.DefinitionFr}\r\n\r\n" +
                    $"Définition EN : {_suggestion.DefinitionEn}";

                btnUtiliser.Enabled = true;
            }
            catch (Exception)
            {
                MessageBox.Show("Assistant indisponible.");
            }
            finally
            {
                btnProposer.Enabled = true;
            }
        }
        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnUtiliser_Click(object sender, EventArgs e)
        {
            if (_suggestion == null)
            {
                MessageBox.Show("Aucune proposition disponible.");
                return;
            }

            using var frm = ActivatorUtilities.CreateInstance<FrmTerme>(
                _serviceProvider, _suggestion);

            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}