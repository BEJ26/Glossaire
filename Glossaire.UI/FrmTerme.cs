using Glossaire.BLL;
using Glossaire.DAL.Entities;

namespace Glossaire.UI
{
    public partial class FrmTerme : Form
    {
        private readonly GlossaireService _service;
        private Terme? _terme;
        private string _origine = "Manuel";
        public FrmTerme(GlossaireService service, Terme? terme = null)
        {
            InitializeComponent();

            _service = service;
            _terme = terme;

            ChargerCategories();

            if (_terme != null)
            {
                this.Text = "Modifier un terme";

                Francais_txt.Text = _terme.TexteFr;
                Anglais_txt.Text = _terme.TexteEn;
                DefinitionFr_txt.Text = _terme.DefinitionFr;
                DefinitionEn_txt.Text = _terme.DefinitionEn;
                Categorie_ComboBox.SelectedValue = _terme.CategorieId;
            }
        }
        public FrmTerme(GlossaireService service, TermeSuggere suggestion) : this(service)
        {
            this.Text = "Ajouter un terme avec IA";

            Francais_txt.Text = suggestion.TexteFr;
            Anglais_txt.Text = suggestion.TexteEn;
            DefinitionFr_txt.Text = suggestion.DefinitionFr;
            DefinitionEn_txt.Text = suggestion.DefinitionEn;

            _origine = "IA";
        }
        private void ChargerCategories()
        {
            var categories = _service.ObtenirCategories();

            Categorie_ComboBox.DataSource = categories;

            Categorie_ComboBox.DisplayMember = "Nom";

            Categorie_ComboBox.ValueMember = "Id";

            Categorie_ComboBox.SelectedIndex = -1;
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            try
            {
                if (Categorie_ComboBox.SelectedIndex == -1)
                {
                    MessageBox.Show("Veuillez choisir une catégorie.");
                    return;
                }

                Terme terme = new Terme
                {
                    Id = _terme?.Id ?? 0,
                    TexteFr = Francais_txt.Text,
                    TexteEn = Anglais_txt.Text,
                    DefinitionFr = DefinitionFr_txt.Text,
                    DefinitionEn = DefinitionEn_txt.Text,
                    CategorieId = (int)Categorie_ComboBox.SelectedValue!,
                    Origine = _terme?.Origine ?? _origine
                };

                if (_terme == null)
                {
                    _service.Ajouter(terme);
                    MessageBox.Show("Le terme a été ajouté avec succès.");
                }
                else
                {
                    _service.Modifier(terme);
                    MessageBox.Show("Le terme a été modifié avec succès.");
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Glossaire.BLL.ValidationException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
    }
}