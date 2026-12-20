namespace Glossaire.UI
{
    partial class FrmAssistant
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
            Label_Terme = new Label();
            Label_Langue = new Label();
            Label_Resultat = new Label();
            Terme_txt = new TextBox();
            Resultat_txt = new TextBox();
            Langue_ComboBox = new ComboBox();
            btnProposer = new Button();
            btnUtiliser = new Button();
            btnFermer = new Button();
            SuspendLayout();
            // 
            // Label_Terme
            // 
            Label_Terme.AutoSize = true;
            Label_Terme.Font = new Font("Segoe UI Variable Text", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Label_Terme.Location = new Point(43, 72);
            Label_Terme.Name = "Label_Terme";
            Label_Terme.Size = new Size(149, 21);
            Label_Terme.TabIndex = 0;
            Label_Terme.Text = "Terme à rechercher :";
            // 
            // Label_Langue
            // 
            Label_Langue.AutoSize = true;
            Label_Langue.Font = new Font("Segoe UI Variable Text", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Label_Langue.Location = new Point(43, 113);
            Label_Langue.Name = "Label_Langue";
            Label_Langue.Size = new Size(68, 21);
            Label_Langue.TabIndex = 1;
            Label_Langue.Text = "Langue :";
            // 
            // Label_Resultat
            // 
            Label_Resultat.AutoSize = true;
            Label_Resultat.Font = new Font("Segoe UI Variable Text", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Label_Resultat.Location = new Point(43, 157);
            Label_Resultat.Name = "Label_Resultat";
            Label_Resultat.Size = new Size(190, 21);
            Label_Resultat.TabIndex = 2;
            Label_Resultat.Text = "Proposition de l'assistant :";
            // 
            // Terme_txt
            // 
            Terme_txt.Location = new Point(239, 73);
            Terme_txt.Name = "Terme_txt";
            Terme_txt.Size = new Size(199, 23);
            Terme_txt.TabIndex = 3;
            // 
            // Resultat_txt
            // 
            Resultat_txt.BackColor = SystemColors.ControlLightLight;
            Resultat_txt.Location = new Point(43, 200);
            Resultat_txt.Multiline = true;
            Resultat_txt.Name = "Resultat_txt";
            Resultat_txt.ReadOnly = true;
            Resultat_txt.ScrollBars = ScrollBars.Vertical;
            Resultat_txt.Size = new Size(500, 200);
            Resultat_txt.TabIndex = 4;
            // 
            // Langue_ComboBox
            // 
            Langue_ComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            Langue_ComboBox.FormattingEnabled = true;
            Langue_ComboBox.Location = new Point(239, 114);
            Langue_ComboBox.Name = "Langue_ComboBox";
            Langue_ComboBox.Size = new Size(199, 24);
            Langue_ComboBox.TabIndex = 5;
            // 
            // btnProposer
            // 
            btnProposer.Font = new Font("Segoe UI Variable Text", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnProposer.Location = new Point(459, 68);
            btnProposer.Name = "btnProposer";
            btnProposer.Size = new Size(181, 33);
            btnProposer.TabIndex = 6;
            btnProposer.Text = "Proposer";
            btnProposer.UseVisualStyleBackColor = true;
            btnProposer.Click += btnProposer_Click;
            // 
            // btnUtiliser
            // 
            btnUtiliser.Font = new Font("Segoe UI Variable Text", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUtiliser.Location = new Point(459, 109);
            btnUtiliser.Name = "btnUtiliser";
            btnUtiliser.Size = new Size(181, 33);
            btnUtiliser.TabIndex = 7;
            btnUtiliser.Text = "Confirmer";
            btnUtiliser.UseVisualStyleBackColor = true;
            btnUtiliser.Click += btnUtiliser_Click;
            // 
            // btnFermer
            // 
            btnFermer.Font = new Font("Segoe UI Variable Text", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFermer.Location = new Point(470, 453);
            btnFermer.Name = "btnFermer";
            btnFermer.Size = new Size(181, 33);
            btnFermer.TabIndex = 8;
            btnFermer.Text = "Fermer";
            btnFermer.UseVisualStyleBackColor = true;
            btnFermer.Click += btnFermer_Click;
            // 
            // FrmAssistant
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 511);
            Controls.Add(btnFermer);
            Controls.Add(btnUtiliser);
            Controls.Add(btnProposer);
            Controls.Add(Langue_ComboBox);
            Controls.Add(Resultat_txt);
            Controls.Add(Terme_txt);
            Controls.Add(Label_Resultat);
            Controls.Add(Label_Langue);
            Controls.Add(Label_Terme);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmAssistant";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Assistant AI";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Label_Terme;
        private Label Label_Langue;
        private Label Label_Resultat;
        private TextBox Terme_txt;
        private TextBox Resultat_txt;
        private ComboBox Langue_ComboBox;
        private Button btnProposer;
        private Button btnUtiliser;
        private Button btnFermer;
    }
}