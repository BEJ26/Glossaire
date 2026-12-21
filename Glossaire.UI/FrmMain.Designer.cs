namespace Glossaire.UI
{
    partial class FrmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnAssistant = new Button();
            btnSupprimer = new Button();
            btnModifier = new Button();
            btnAjouter = new Button();
            Termes_dataGridView = new DataGridView();
            btnRechercher = new Button();
            Recherche_txt = new TextBox();
            Label_Recherche = new Label();
            Label_Categorie = new Label();
            Categorie_ComboBox = new ComboBox();
            btnPrecedent = new Button();
            btnSuivant = new Button();
            Label_Page = new Label();
            btnExporter = new Button();
            btnImporter = new Button();
            btnCategories = new Button();
            ((System.ComponentModel.ISupportInitialize)Termes_dataGridView).BeginInit();
            SuspendLayout();
            // 
            // btnAssistant
            // 
            btnAssistant.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAssistant.Location = new Point(781, 44);
            btnAssistant.Name = "btnAssistant";
            btnAssistant.Size = new Size(167, 37);
            btnAssistant.TabIndex = 0;
            btnAssistant.Text = "Assistant AI";
            btnAssistant.UseVisualStyleBackColor = true;
            btnAssistant.Click += btnAssistant_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSupprimer.Location = new Point(535, 44);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(167, 37);
            btnSupprimer.TabIndex = 1;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnModifier
            // 
            btnModifier.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnModifier.Location = new Point(288, 44);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(167, 37);
            btnModifier.TabIndex = 2;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnAjouter
            // 
            btnAjouter.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAjouter.Location = new Point(39, 44);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(167, 37);
            btnAjouter.TabIndex = 3;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // Termes_dataGridView
            // 
            Termes_dataGridView.AllowUserToAddRows = false;
            Termes_dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Termes_dataGridView.BackgroundColor = SystemColors.ActiveCaption;
            Termes_dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Termes_dataGridView.GridColor = SystemColors.InactiveBorder;
            Termes_dataGridView.Location = new Point(30, 261);
            Termes_dataGridView.MultiSelect = false;
            Termes_dataGridView.Name = "Termes_dataGridView";
            Termes_dataGridView.ReadOnly = true;
            Termes_dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Termes_dataGridView.Size = new Size(918, 289);
            Termes_dataGridView.TabIndex = 4;
            // 
            // btnRechercher
            // 
            btnRechercher.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRechercher.Location = new Point(781, 201);
            btnRechercher.Name = "btnRechercher";
            btnRechercher.Size = new Size(167, 37);
            btnRechercher.TabIndex = 5;
            btnRechercher.Text = "Rechercher";
            btnRechercher.UseVisualStyleBackColor = true;
            btnRechercher.Click += btnRechercher_Click;
            // 
            // Recherche_txt
            // 
            Recherche_txt.Font = new Font("Segoe UI Variable Text", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Recherche_txt.Location = new Point(258, 122);
            Recherche_txt.Name = "Recherche_txt";
            Recherche_txt.Size = new Size(690, 35);
            Recherche_txt.TabIndex = 6;
            // 
            // Label_Recherche
            // 
            Label_Recherche.AutoSize = true;
            Label_Recherche.Font = new Font("Segoe UI Variable Text", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Label_Recherche.Location = new Point(30, 125);
            Label_Recherche.Name = "Label_Recherche";
            Label_Recherche.Size = new Size(222, 28);
            Label_Recherche.TabIndex = 7;
            Label_Recherche.Text = "Rechercher un terme : ";
            // 
            // Label_Categorie
            // 
            Label_Categorie.AutoSize = true;
            Label_Categorie.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Label_Categorie.Location = new Point(365, 206);
            Label_Categorie.Name = "Label_Categorie";
            Label_Categorie.Size = new Size(108, 26);
            Label_Categorie.TabIndex = 8;
            Label_Categorie.Text = "Categorie : ";
            // 
            // Categorie_ComboBox
            // 
            Categorie_ComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            Categorie_ComboBox.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Categorie_ComboBox.FormattingEnabled = true;
            Categorie_ComboBox.Location = new Point(481, 203);
            Categorie_ComboBox.Name = "Categorie_ComboBox";
            Categorie_ComboBox.Size = new Size(233, 34);
            Categorie_ComboBox.TabIndex = 9;
            // 
            // btnPrecedent
            // 
            btnPrecedent.Location = new Point(30, 560);
            btnPrecedent.Name = "btnPrecedent";
            btnPrecedent.Size = new Size(75, 23);
            btnPrecedent.TabIndex = 10;
            btnPrecedent.Text = "Precedent";
            btnPrecedent.UseVisualStyleBackColor = true;
            btnPrecedent.Click += btnPrecedent_Click;
            // 
            // btnSuivant
            // 
            btnSuivant.Location = new Point(174, 560);
            btnSuivant.Name = "btnSuivant";
            btnSuivant.Size = new Size(75, 23);
            btnSuivant.TabIndex = 11;
            btnSuivant.Text = "Suivant";
            btnSuivant.UseVisualStyleBackColor = true;
            btnSuivant.Click += btnSuivant_Click;
            // 
            // Label_Page
            // 
            Label_Page.AutoSize = true;
            Label_Page.Location = new Point(111, 563);
            Label_Page.Name = "Label_Page";
            Label_Page.Size = new Size(57, 16);
            Label_Page.TabIndex = 12;
            Label_Page.Text = "Page 1 / 1";
            // 
            // btnExporter
            // 
            btnExporter.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExporter.Location = new Point(748, 556);
            btnExporter.Name = "btnExporter";
            btnExporter.Size = new Size(89, 31);
            btnExporter.TabIndex = 13;
            btnExporter.Text = "Exporter CSV";
            btnExporter.UseVisualStyleBackColor = true;
            btnExporter.Click += btnExporter_Click;
            // 
            // btnImporter
            // 
            btnImporter.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnImporter.Location = new Point(853, 556);
            btnImporter.Name = "btnImporter";
            btnImporter.Size = new Size(95, 31);
            btnImporter.TabIndex = 14;
            btnImporter.Text = "Importer CSV";
            btnImporter.UseVisualStyleBackColor = true;
            btnImporter.Click += btnImporter_Click;
            // 
            // btnCategories
            // 
            btnCategories.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCategories.Location = new Point(30, 201);
            btnCategories.Name = "btnCategories";
            btnCategories.Size = new Size(217, 37);
            btnCategories.TabIndex = 15;
            btnCategories.Text = "Gerer les categories";
            btnCategories.UseVisualStyleBackColor = true;
            btnCategories.Click += btnCategories_Click;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(984, 611);
            Controls.Add(btnCategories);
            Controls.Add(btnImporter);
            Controls.Add(btnExporter);
            Controls.Add(Label_Page);
            Controls.Add(btnSuivant);
            Controls.Add(btnPrecedent);
            Controls.Add(Categorie_ComboBox);
            Controls.Add(Label_Categorie);
            Controls.Add(Label_Recherche);
            Controls.Add(Recherche_txt);
            Controls.Add(btnRechercher);
            Controls.Add(Termes_dataGridView);
            Controls.Add(btnAjouter);
            Controls.Add(btnModifier);
            Controls.Add(btnSupprimer);
            Controls.Add(btnAssistant);
            MinimumSize = new Size(800, 500);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Glossaire informatique bilingue";
            ((System.ComponentModel.ISupportInitialize)Termes_dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAssistant;
        private Button btnSupprimer;
        private Button btnModifier;
        private Button btnAjouter;
        private DataGridView Termes_dataGridView;
        private Button btnRechercher;
        private TextBox Recherche_txt;
        private Label Label_Recherche;
        private Label Label_Categorie;
        private ComboBox Categorie_ComboBox;
        private Button btnPrecedent;
        private Button btnSuivant;
        private Label Label_Page;
        private Button btnExporter;
        private Button btnImporter;
        private Button btnCategories;
    }
}