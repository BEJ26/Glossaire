using Glossaire.BLL;

namespace Glossaire.UI
{
    public partial class FrmTerme : Form
    {
        private readonly GlossaireService _service;

        public FrmTerme(GlossaireService service)
        {
            InitializeComponent();

            _service = service;

            ChargerCategories();
        }
        private void ChargerCategories()
        {
            var categories = _service.ObtenirCategories();

            Categorie_ComboBox.DataSource = categories;

            Categorie_ComboBox.DisplayMember = "Nom";

            Categorie_ComboBox.ValueMember = "Id";

            Categorie_ComboBox.SelectedIndex = -1;
        }
    }
}