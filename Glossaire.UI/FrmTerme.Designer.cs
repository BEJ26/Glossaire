namespace Glossaire.UI
{
    partial class FrmTerme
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
            Label_Francais = new Label();
            Label_Anglais = new Label();
            Label_DefinitionFr = new Label();
            Label_DefinitionEn = new Label();
            Label_Categorie = new Label();
            DefinitionFr_txt = new TextBox();
            DefinitionEn_txt = new TextBox();
            Anglais_txt = new TextBox();
            Francais_txt = new TextBox();
            Categorie_ComboBox = new ComboBox();
            btnEnregistrer = new Button();
            btnAnnuler = new Button();
            SuspendLayout();
            // 
            // Label_Francais
            // 
            Label_Francais.AutoSize = true;
            Label_Francais.Location = new Point(46, 21);
            Label_Francais.Name = "Label_Francais";
            Label_Francais.Size = new Size(93, 16);
            Label_Francais.TabIndex = 0;
            Label_Francais.Text = "Terme Francais : ";
            // 
            // Label_Anglais
            // 
            Label_Anglais.AutoSize = true;
            Label_Anglais.Location = new Point(46, 50);
            Label_Anglais.Name = "Label_Anglais";
            Label_Anglais.Size = new Size(86, 16);
            Label_Anglais.TabIndex = 1;
            Label_Anglais.Text = "Terme Anglais :";
            // 
            // Label_DefinitionFr
            // 
            Label_DefinitionFr.AutoSize = true;
            Label_DefinitionFr.Location = new Point(53, 104);
            Label_DefinitionFr.Name = "Label_DefinitionFr";
            Label_DefinitionFr.Size = new Size(115, 16);
            Label_DefinitionFr.TabIndex = 2;
            Label_DefinitionFr.Text = "Definition francaise :";
            // 
            // Label_DefinitionEn
            // 
            Label_DefinitionEn.AutoSize = true;
            Label_DefinitionEn.Location = new Point(53, 212);
            Label_DefinitionEn.Name = "Label_DefinitionEn";
            Label_DefinitionEn.Size = new Size(111, 16);
            Label_DefinitionEn.TabIndex = 3;
            Label_DefinitionEn.Text = "Definition anglaise :";
            // 
            // Label_Categorie
            // 
            Label_Categorie.AutoSize = true;
            Label_Categorie.Location = new Point(53, 310);
            Label_Categorie.Name = "Label_Categorie";
            Label_Categorie.Size = new Size(63, 16);
            Label_Categorie.TabIndex = 4;
            Label_Categorie.Text = "Categorie :";
            // 
            // DefinitionFr_txt
            // 
            DefinitionFr_txt.Location = new Point(174, 101);
            DefinitionFr_txt.Multiline = true;
            DefinitionFr_txt.Name = "DefinitionFr_txt";
            DefinitionFr_txt.ScrollBars = ScrollBars.Vertical;
            DefinitionFr_txt.Size = new Size(400, 80);
            DefinitionFr_txt.TabIndex = 5;
            // 
            // DefinitionEn_txt
            // 
            DefinitionEn_txt.Location = new Point(174, 212);
            DefinitionEn_txt.Multiline = true;
            DefinitionEn_txt.Name = "DefinitionEn_txt";
            DefinitionEn_txt.ScrollBars = ScrollBars.Vertical;
            DefinitionEn_txt.Size = new Size(400, 80);
            DefinitionEn_txt.TabIndex = 6;
            // 
            // Anglais_txt
            // 
            Anglais_txt.Location = new Point(145, 47);
            Anglais_txt.Name = "Anglais_txt";
            Anglais_txt.Size = new Size(140, 23);
            Anglais_txt.TabIndex = 8;
            // 
            // Francais_txt
            // 
            Francais_txt.Location = new Point(145, 18);
            Francais_txt.Name = "Francais_txt";
            Francais_txt.Size = new Size(140, 23);
            Francais_txt.TabIndex = 9;
            // 
            // Categorie_ComboBox
            // 
            Categorie_ComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            Categorie_ComboBox.FormattingEnabled = true;
            Categorie_ComboBox.Location = new Point(174, 307);
            Categorie_ComboBox.Name = "Categorie_ComboBox";
            Categorie_ComboBox.Size = new Size(140, 24);
            Categorie_ComboBox.TabIndex = 10;
            // 
            // btnEnregistrer
            // 
            btnEnregistrer.Location = new Point(318, 18);
            btnEnregistrer.Name = "btnEnregistrer";
            btnEnregistrer.Size = new Size(142, 45);
            btnEnregistrer.TabIndex = 11;
            btnEnregistrer.Text = "Enregistrer";
            btnEnregistrer.UseVisualStyleBackColor = true;
            btnEnregistrer.Click += btnEnregistrer_Click;
            // 
            // btnAnnuler
            // 
            btnAnnuler.DialogResult = DialogResult.Cancel;
            btnAnnuler.Location = new Point(467, 19);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(142, 42);
            btnAnnuler.TabIndex = 12;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // FrmTerme
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(634, 561);
            Controls.Add(btnAnnuler);
            Controls.Add(btnEnregistrer);
            Controls.Add(Categorie_ComboBox);
            Controls.Add(Francais_txt);
            Controls.Add(Anglais_txt);
            Controls.Add(DefinitionEn_txt);
            Controls.Add(DefinitionFr_txt);
            Controls.Add(Label_Categorie);
            Controls.Add(Label_DefinitionEn);
            Controls.Add(Label_DefinitionFr);
            Controls.Add(Label_Anglais);
            Controls.Add(Label_Francais);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmTerme";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ajouter un terme";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Label_Francais;
        private Label Label_Anglais;
        private Label Label_DefinitionFr;
        private Label Label_DefinitionEn;
        private Label Label_Categorie;
        private TextBox DefinitionFr_txt;
        private TextBox DefinitionEn_txt;
        private TextBox Anglais_txt;
        private TextBox Francais_txt;
        private ComboBox Categorie_ComboBox;
        private Button btnEnregistrer;
        private Button btnAnnuler;
    }
}