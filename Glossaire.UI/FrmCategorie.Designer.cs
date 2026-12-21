namespace Glossaire.UI
{
    partial class FrmCategorie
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
            Label_Nom = new Label();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnSupprimer = new Button();
            btnFermer = new Button();
            Nom_txt = new TextBox();
            Categories_DataGridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)Categories_DataGridView).BeginInit();
            SuspendLayout();
            // 
            // Label_Nom
            // 
            Label_Nom.AutoSize = true;
            Label_Nom.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Label_Nom.Location = new Point(40, 57);
            Label_Nom.Name = "Label_Nom";
            Label_Nom.Size = new Size(197, 26);
            Label_Nom.TabIndex = 0;
            Label_Nom.Text = "Nom de la categorie : ";
            // 
            // btnAjouter
            // 
            btnAjouter.Font = new Font("Segoe UI Variable Text", 12F);
            btnAjouter.Location = new Point(40, 137);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(122, 37);
            btnAjouter.TabIndex = 1;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.Font = new Font("Segoe UI Variable Text", 12F);
            btnModifier.Location = new Point(184, 137);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(122, 37);
            btnModifier.TabIndex = 2;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Font = new Font("Segoe UI Variable Text", 12F);
            btnSupprimer.Location = new Point(329, 137);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(122, 37);
            btnSupprimer.TabIndex = 3;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnFermer
            // 
            btnFermer.Font = new Font("Segoe UI Variable Text", 12F);
            btnFermer.Location = new Point(473, 137);
            btnFermer.Name = "btnFermer";
            btnFermer.Size = new Size(122, 37);
            btnFermer.TabIndex = 4;
            btnFermer.Text = "Fermer";
            btnFermer.UseVisualStyleBackColor = true;
            btnFermer.Click += btnFermer_Click;
            // 
            // Nom_txt
            // 
            Nom_txt.Font = new Font("Segoe UI Variable Text", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Nom_txt.Location = new Point(243, 58);
            Nom_txt.Name = "Nom_txt";
            Nom_txt.Size = new Size(352, 29);
            Nom_txt.TabIndex = 5;
            // 
            // Categories_DataGridView
            // 
            Categories_DataGridView.AllowUserToAddRows = false;
            Categories_DataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Categories_DataGridView.BackgroundColor = SystemColors.ActiveCaption;
            Categories_DataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Categories_DataGridView.GridColor = SystemColors.InactiveBorder;
            Categories_DataGridView.Location = new Point(40, 192);
            Categories_DataGridView.MultiSelect = false;
            Categories_DataGridView.Name = "Categories_DataGridView";
            Categories_DataGridView.ReadOnly = true;
            Categories_DataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Categories_DataGridView.Size = new Size(555, 150);
            Categories_DataGridView.TabIndex = 6;
            Categories_DataGridView.SelectionChanged += Categories_DataGridView_SelectionChanged;
            // 
            // FrmCategorie
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(634, 411);
            Controls.Add(Categories_DataGridView);
            Controls.Add(Nom_txt);
            Controls.Add(btnFermer);
            Controls.Add(btnSupprimer);
            Controls.Add(btnModifier);
            Controls.Add(btnAjouter);
            Controls.Add(Label_Nom);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmCategorie";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestion des catégories";
            ((System.ComponentModel.ISupportInitialize)Categories_DataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Label_Nom;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnSupprimer;
        private Button btnFermer;
        private TextBox Nom_txt;
        private DataGridView Categories_DataGridView;
    }
}