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
            ((System.ComponentModel.ISupportInitialize)Termes_dataGridView).BeginInit();
            SuspendLayout();
            // 
            // btnAssistant
            // 
            btnAssistant.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAssistant.Location = new Point(763, 469);
            btnAssistant.Name = "btnAssistant";
            btnAssistant.Size = new Size(154, 37);
            btnAssistant.TabIndex = 0;
            btnAssistant.Text = "Assistant AI";
            btnAssistant.UseVisualStyleBackColor = true;
            btnAssistant.Click += btnAssistant_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSupprimer.Location = new Point(515, 469);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(154, 37);
            btnSupprimer.TabIndex = 1;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnModifier
            // 
            btnModifier.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnModifier.Location = new Point(273, 469);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(154, 37);
            btnModifier.TabIndex = 2;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnAjouter
            // 
            btnAjouter.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAjouter.Location = new Point(30, 469);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(154, 37);
            btnAjouter.TabIndex = 3;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // Termes_dataGridView
            // 
            Termes_dataGridView.AllowUserToAddRows = false;
            Termes_dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Termes_dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Termes_dataGridView.Location = new Point(30, 119);
            Termes_dataGridView.MultiSelect = false;
            Termes_dataGridView.Name = "Termes_dataGridView";
            Termes_dataGridView.ReadOnly = true;
            Termes_dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Termes_dataGridView.Size = new Size(887, 320);
            Termes_dataGridView.TabIndex = 4;
            // 
            // btnRechercher
            // 
            btnRechercher.Font = new Font("Segoe UI Variable Text", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRechercher.Location = new Point(566, 25);
            btnRechercher.Name = "btnRechercher";
            btnRechercher.Size = new Size(116, 35);
            btnRechercher.TabIndex = 5;
            btnRechercher.Text = "Rechercher";
            btnRechercher.UseVisualStyleBackColor = true;
            btnRechercher.Click += btnRechercher_Click;
            // 
            // Recherche_txt
            // 
            Recherche_txt.Location = new Point(258, 33);
            Recherche_txt.Name = "Recherche_txt";
            Recherche_txt.Size = new Size(282, 23);
            Recherche_txt.TabIndex = 6;
            // 
            // Label_Recherche
            // 
            Label_Recherche.AutoSize = true;
            Label_Recherche.Font = new Font("Segoe UI Variable Text", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Label_Recherche.Location = new Point(30, 28);
            Label_Recherche.Name = "Label_Recherche";
            Label_Recherche.Size = new Size(222, 28);
            Label_Recherche.TabIndex = 7;
            Label_Recherche.Text = "Rechercher un terme : ";
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 611);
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
    }
}