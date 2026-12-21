using Glossaire.BLL;

namespace Glossaire.UI
{
    public partial class FrmCategorie : Form
    {
        private readonly GlossaireService _service;

        public FrmCategorie(GlossaireService service)
        {
            InitializeComponent();

            _service = service;

            ChargerCategories();
        }

        private void ChargerCategories()
        {
            Categories_DataGridView.DataSource = null;
            Categories_DataGridView.DataSource = _service.ObtenirCategories();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            try
            {
                _service.AjouterCategorie(Nom_txt.Text);

                MessageBox.Show("Catégorie ajoutée avec succès.");

                Nom_txt.Clear();
                ChargerCategories();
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
        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (Categories_DataGridView.CurrentRow?.DataBoundItem
                is not Glossaire.DAL.Entities.Categorie categorie)
            {
                MessageBox.Show("Veuillez sélectionner une catégorie.");
                return;
            }

            try
            {
                _service.ModifierCategorie(categorie.Id, Nom_txt.Text);

                MessageBox.Show("Catégorie modifiée avec succès.");

                Nom_txt.Clear();
                ChargerCategories();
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
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (Categories_DataGridView.CurrentRow?.DataBoundItem
                is not Glossaire.DAL.Entities.Categorie categorie)
            {
                MessageBox.Show("Veuillez sélectionner une catégorie.");
                return;
            }

            DialogResult confirmation = MessageBox.Show($"Voulez-vous supprimer '{categorie.Nom}' ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                _service.SupprimerCategorie(categorie.Id);
                MessageBox.Show("Catégorie supprimée avec succès.");
                Nom_txt.Clear();
                ChargerCategories();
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

        private void btnFermer_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Categories_DataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (Categories_DataGridView.CurrentRow?.DataBoundItem is Glossaire.DAL.Entities.Categorie categorie)
            {
                Nom_txt.Text = categorie.Nom;
            }
        }
    }
}