using Glossaire.BLL;

namespace Glossaire.UI
{
    public partial class FrmMain : Form
    {
        private readonly GlossaireService _service;

        public FrmMain(GlossaireService service)
        {
            InitializeComponent();

            _service = service;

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
    }
}