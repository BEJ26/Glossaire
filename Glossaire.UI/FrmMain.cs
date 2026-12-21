using Glossaire.BLL;
using Glossaire.DAL.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace Glossaire.UI
{
    public partial class FrmMain : Form
    {
        private readonly GlossaireService _service;
        private readonly IServiceProvider _serviceProvider;
        private readonly ImportExportService _importExportService;
        private int _pageActuelle = 1;
        private int _taillePage = 20;
        private int _totalPages = 1;
        public FrmMain(GlossaireService service, IServiceProvider serviceProvider, ImportExportService importExportService)
        {
            InitializeComponent();

            _service = service;
            _serviceProvider = serviceProvider;
            _importExportService = importExportService;

            ConfigurerGrille();
            ChargerCategories();
            AfficherPage();
        }
        private void ConfigurerGrille()
        {
            Termes_dataGridView.AutoGenerateColumns = true;

            Termes_dataGridView.ReadOnly = true;

            Termes_dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            Termes_dataGridView.MultiSelect = false;

            Termes_dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void ChargerCategories()
        {
            var categories = _service.ObtenirCategories();

            categories.Insert(0, new Glossaire.DAL.Entities.Categorie
            {
                Id = 0,
                Nom = "Toutes les catégories"
            });

            Categorie_ComboBox.DataSource = categories;
            Categorie_ComboBox.DisplayMember = "Nom";
            Categorie_ComboBox.ValueMember = "Id";
            Categorie_ComboBox.SelectedIndex = 0;
        }
        private void AfficherPage()
        {
            string texte = Recherche_txt.Text.Trim();
            int categorieId = Categorie_ComboBox.SelectedValue is int id ? id : 0;
            var termes = _service.Rechercher(texte, categorieId);
            int totalTermes = _service.Compter(texte, categorieId);

            _totalPages = Math.Max(1, (int)Math.Ceiling((double)termes.Count / _taillePage));  //Math.Ceiling From Codecademy.com : Math.Ceiling() is a class method that always rounds up to the next full integer. It is used to return the smallest integer greater than or equal to the specified number.
            _pageActuelle = Math.Clamp(_pageActuelle, 1, _totalPages); //Math.Clamp From Codecademy.com : The Math.Clamp() is a static method that returns the value clamped to the inclusive range of min and max.
            var termesPage = _service.RechercherPage(texte, categorieId, _pageActuelle, _taillePage);

            Termes_dataGridView.DataSource = null;
            Termes_dataGridView.DataSource = termesPage.Select(t => new
            {
                t.Id,
                t.TexteFr,
                t.TexteEn,
                t.DefinitionFr,
                t.DefinitionEn,
                Categorie = t.Categorie?.Nom,
                t.Origine
            }).ToList();
            Label_Page.Text = $"Page {_pageActuelle} / {_totalPages}";
            btnPrecedent.Enabled = _pageActuelle > 1;
            btnSuivant.Enabled = _pageActuelle < _totalPages;
        }
        private void btnRechercher_Click(object sender, EventArgs e)
        {
            try
            {
                _pageActuelle = 1;
                AfficherPage();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la recherche : " + ex.Message);
            }
        }
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            using var frm = _serviceProvider.GetRequiredService<FrmTerme>();
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                _pageActuelle = 1;
                AfficherPage();
            }
        }
        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (Termes_dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner un terme à modifier.");
                return;
            }

            int id = Convert.ToInt32(Termes_dataGridView.CurrentRow.Cells["Id"].Value);
            Terme? terme = _service.ObtenirParId(id);
            if (terme == null)
            {
                MessageBox.Show("Le terme est introuvable.");
                return;
            }

            using var frm = ActivatorUtilities.CreateInstance<FrmTerme>(_serviceProvider, terme);
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                _pageActuelle = 1;
                AfficherPage();
            }
        }
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (Termes_dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner un terme à supprimer.");
                return;
            }

            int id = Convert.ToInt32(Termes_dataGridView.CurrentRow.Cells["Id"].Value);
            Terme? terme = _service.ObtenirParId(id);
            if (terme == null)
            {
                MessageBox.Show("Le terme est introuvable.");
                return;
            }
            DialogResult confirmation = MessageBox.Show($"Voulez-vous vraiment supprimer '{terme.TexteFr}' ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmation == DialogResult.Yes)
            {
                try
                {
                    _service.Supprimer(id);
                    MessageBox.Show("Le terme a été supprimé avec succès.");
                    _pageActuelle = 1;
                    AfficherPage();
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
                _pageActuelle = 1;
                AfficherPage();
            }
        }
        private void btnPrecedent_Click(object sender, EventArgs e)
        {
            if (_pageActuelle > 1)
            {
                _pageActuelle--;
                AfficherPage();
            }
        }
        private void btnSuivant_Click(object sender, EventArgs e)
        {
            if (_pageActuelle < _totalPages)
            {
                _pageActuelle++;
                AfficherPage();
            }
        }
        private void btnExporter_Click(object sender, EventArgs e)
        {
            using SaveFileDialog dialogue = new SaveFileDialog();
            dialogue.Filter = "Fichier CSV (*.csv)|*.csv";
            dialogue.FileName = "Glossaire.csv";
            dialogue.Title = "Exporter le glossaire";

            if (dialogue.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _importExportService.ExporterCsv(dialogue.FileName);
                    MessageBox.Show("Le glossaire a été exporté avec succès.", "Exportation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Erreur lors de l'exportation : " + ex.Message
                    );
                }
            }
        }
        private void btnImporter_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialogue = new OpenFileDialog();
            dialogue.Filter = "Fichier CSV (*.csv)|*.csv";
            dialogue.Title = "Importer un glossaire";

            if (dialogue.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    int nombre = _importExportService.ImporterCsv(dialogue.FileName);
                    MessageBox.Show($"{nombre} terme(s) importé(s) avec succès.", "Importation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _pageActuelle = 1;
                    AfficherPage();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de l'importation : " + ex.Message);
                }
            }
        }
        private void btnCategories_Click(object sender, EventArgs e)
        {
            using var frm = _serviceProvider.GetRequiredService<FrmCategorie>();
            frm.ShowDialog(this);

            ChargerCategories();
            _pageActuelle = 1;
            AfficherPage();
        }
    }
}