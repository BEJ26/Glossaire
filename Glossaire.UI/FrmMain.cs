using Glossaire.BLL;
using Glossaire.DAL.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace Glossaire.UI
{
    public partial class FrmMain : Form
    {
        private readonly GlossaireService _service;
        private readonly IServiceProvider _serviceProvider;

        public FrmMain(GlossaireService service, IServiceProvider serviceProvider)
        {
            InitializeComponent();

            _service = service;
            _serviceProvider = serviceProvider;

            ConfigurerGrille();
        }

        private void ConfigurerGrille()
        {
            Termes_dataGridView.AutoGenerateColumns = true;

            Termes_dataGridView.ReadOnly = true;

            Termes_dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            Termes_dataGridView.MultiSelect = false;

            Termes_dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            string recherche = Recherche_txt.Text;

            if (string.IsNullOrWhiteSpace(recherche))
            {
                MessageBox.Show("Veuillez entrer un terme à rechercher.");
                return;
            }

            var termes = _service.Rechercher(recherche);

            Termes_dataGridView.DataSource = termes;

            if (termes.Count == 0)
            {
                MessageBox.Show("Aucun terme trouvé.");
            }
        }
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            using var frm = _serviceProvider.GetRequiredService<FrmTerme>();

            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                Recherche_txt.Clear();
                Termes_dataGridView.DataSource = null;
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (Termes_dataGridView.CurrentRow == null || Termes_dataGridView.CurrentRow.DataBoundItem is not Terme)
            {
                MessageBox.Show("Veuillez sélectionner un terme à modifier.");
                return;
            }

            Terme termeSelectionne = (Terme)Termes_dataGridView.CurrentRow.DataBoundItem;
            Terme? terme = _service.ObtenirParId(termeSelectionne.Id);
            if (terme == null)
            {
                MessageBox.Show("Le terme est introuvable.");
                return;
            }

            using var frm = ActivatorUtilities.CreateInstance<FrmTerme>(_serviceProvider, terme);
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                btnRechercher_Click(sender, e);
            }
        }
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (Termes_dataGridView.CurrentRow == null ||
                Termes_dataGridView.CurrentRow.DataBoundItem is not Terme)
            {
                MessageBox.Show("Veuillez sélectionner un terme à supprimer.");
                return;
            }
            Terme terme = (Terme)Termes_dataGridView.CurrentRow.DataBoundItem;
            DialogResult confirmation = MessageBox.Show($"Voulez-vous vraiment supprimer '{terme.TexteFr}' ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmation == DialogResult.Yes)
            {
                try
                {
                    _service.Supprimer(terme.Id);
                    MessageBox.Show("Le terme a été supprimé avec succès.");
                    btnRechercher_Click(sender, e);
                }
                catch (ValidationException ex)
                {
                    MessageBox.Show(ex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message);
                }
            }
        }
        private void btnAssistant_Click(object sender, EventArgs e)
        {
            using var frm = _serviceProvider.GetRequiredService<FrmAssistant>();

            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                Recherche_txt.Clear();
                Termes_dataGridView.DataSource = null;
            }
        }
    }
}