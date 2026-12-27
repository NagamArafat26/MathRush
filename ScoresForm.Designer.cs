namespace Matematik_koşusu_oyunu
{
    partial class ScoresForm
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
            lvSkorlar = new ListView();
            pnlGrafik = new Panel();
            lblOzet = new Label();
            btnDosya = new Button();
            SuspendLayout();
            // 
            // lvSkorlar
            // 
            lvSkorlar.BackColor = Color.FromArgb(236, 228, 250);
            lvSkorlar.BorderStyle = BorderStyle.None;
            lvSkorlar.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lvSkorlar.ForeColor = Color.FromArgb(75, 68, 112);
            lvSkorlar.FullRowSelect = true;
            lvSkorlar.HeaderStyle = ColumnHeaderStyle.None;
            lvSkorlar.Location = new Point(106, 158);
            lvSkorlar.Name = "lvSkorlar";
            lvSkorlar.Size = new Size(790, 142);
            lvSkorlar.TabIndex = 0;
            lvSkorlar.UseCompatibleStateImageBehavior = false;
            lvSkorlar.View = View.Details;
            // 
            // pnlGrafik
            // 
            pnlGrafik.BackColor = Color.FromArgb(236, 228, 250);
            pnlGrafik.Location = new Point(100, 330);
            pnlGrafik.Name = "pnlGrafik";
            pnlGrafik.Size = new Size(800, 184);
            pnlGrafik.TabIndex = 1;
            // 
            // lblOzet
            // 
            lblOzet.AutoSize = true;
            lblOzet.BackColor = Color.FromArgb(255, 246, 238);
            lblOzet.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOzet.ForeColor = Color.FromArgb(75, 68, 112);
            lblOzet.Location = new Point(95, 560);
            lblOzet.Name = "lblOzet";
            lblOzet.Size = new Size(143, 28);
            lblOzet.TabIndex = 2;
            lblOzet.Text = "No games yet";
            // 
            // btnDosya
            // 
            btnDosya.BackColor = Color.FromArgb(255, 246, 238);
            btnDosya.BackgroundImage = Properties.Resources.buton_dosya;
            btnDosya.BackgroundImageLayout = ImageLayout.Stretch;
            btnDosya.FlatAppearance.BorderSize = 0;
            btnDosya.FlatStyle = FlatStyle.Flat;
            btnDosya.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDosya.ForeColor = Color.FromArgb(74, 21, 38);
            btnDosya.Location = new Point(620, 540);
            btnDosya.Name = "btnDosya";
            btnDosya.Padding = new Padding(0, 0, 0, 15);
            btnDosya.Size = new Size(250, 68);
            btnDosya.TabIndex = 3;
            btnDosya.Text = "Save to file";
            btnDosya.UseVisualStyleBackColor = false;
            // 
            // ScoresForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.skor;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1000, 673);
            Controls.Add(btnDosya);
            Controls.Add(lblOzet);
            Controls.Add(pnlGrafik);
            Controls.Add(lvSkorlar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ScoresForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Scores";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView lvSkorlar;
        private Panel pnlGrafik;
        private Label lblOzet;
        private Button btnDosya;
    }
}