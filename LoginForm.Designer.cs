namespace Matematik_koşusu_oyunu
{
    partial class LoginForm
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
            lblBaslik = new Label();
            label2 = new Label();
            btnGiris = new Button();
            btnKayit = new Button();
            txtKullanici = new TextBox();
            txtSifre = new TextBox();
            label3 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.BackColor = Color.FromArgb(255, 246, 238);
            lblBaslik.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBaslik.Location = new Point(138, 128);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(300, 55);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Welcome!";
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(255, 246, 238);
            label2.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(75, 68, 112);
            label2.Location = new Point(111, 224);
            label2.Name = "label2";
            label2.Size = new Size(121, 31);
            label2.TabIndex = 1;
            label2.Text = "Username";
            // 
            // btnGiris
            // 
            btnGiris.BackColor = Color.FromArgb(255, 246, 238);
            btnGiris.BackgroundImage = Properties.Resources.buton_pembe1;
            btnGiris.BackgroundImageLayout = ImageLayout.Stretch;
            btnGiris.FlatAppearance.BorderColor = Color.FromArgb(255, 246, 238);
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGiris.ForeColor = Color.FromArgb(74, 21, 38);
            btnGiris.Location = new Point(105, 422);
            btnGiris.Name = "btnGiris";
            btnGiris.Padding = new Padding(0, 0, 0, 10);
            btnGiris.Size = new Size(365, 63);
            btnGiris.TabIndex = 2;
            btnGiris.Text = "Log in";
            btnGiris.UseVisualStyleBackColor = false;
            // 
            // btnKayit
            // 
            btnKayit.BackColor = Color.FromArgb(255, 246, 238);
            btnKayit.BackgroundImage = Properties.Resources.buton_pembe;
            btnKayit.BackgroundImageLayout = ImageLayout.Stretch;
            btnKayit.FlatAppearance.BorderSize = 0;
            btnKayit.FlatStyle = FlatStyle.Flat;
            btnKayit.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKayit.ForeColor = Color.FromArgb(74, 21, 38);
            btnKayit.Location = new Point(105, 490);
            btnKayit.Name = "btnKayit";
            btnKayit.Padding = new Padding(0, 0, 0, 10);
            btnKayit.Size = new Size(365, 63);
            btnKayit.TabIndex = 3;
            btnKayit.Text = "Sign up";
            btnKayit.UseVisualStyleBackColor = false;
            // 
            // txtKullanici
            // 
            txtKullanici.BackColor = Color.FromArgb(236, 228, 250);
            txtKullanici.BorderStyle = BorderStyle.None;
            txtKullanici.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtKullanici.ForeColor = Color.FromArgb(43, 35, 80);
            txtKullanici.Location = new Point(128, 266);
            txtKullanici.Name = "txtKullanici";
            txtKullanici.Size = new Size(320, 30);
            txtKullanici.TabIndex = 4;
            // 
            // txtSifre
            // 
            txtSifre.BackColor = Color.FromArgb(236, 228, 250);
            txtSifre.BorderStyle = BorderStyle.None;
            txtSifre.Location = new Point(128, 354);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(320, 20);
            txtSifre.TabIndex = 5;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(255, 246, 238);
            label3.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(75, 68, 112);
            label3.Location = new Point(112, 313);
            label3.Name = "label3";
            label3.Size = new Size(114, 31);
            label3.TabIndex = 6;
            label3.Text = "Password";
            // 
            // label1
            // 
            label1.BackColor = Color.FromArgb(255, 246, 238);
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(123, 111, 168);
            label1.Location = new Point(138, 182);
            label1.Name = "label1";
            label1.Size = new Size(300, 32);
            label1.TabIndex = 7;
            label1.Text = "Math Rush";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LoginForm
            // 
            AcceptButton = btnGiris;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            BackgroundImage = Properties.Resources.giris;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(575, 673);
            Controls.Add(label1);
            Controls.Add(label3);
            Controls.Add(txtSifre);
            Controls.Add(txtKullanici);
            Controls.Add(btnKayit);
            Controls.Add(btnGiris);
            Controls.Add(label2);
            Controls.Add(lblBaslik);
            ForeColor = Color.FromArgb(43, 35, 80);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Location = new Point(108, 246);
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LoginForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label label2;
        private Button btnGiris;
        private Button btnKayit;
        private TextBox txtKullanici;
        private TextBox txtSifre;
        private Label label3;
        private Label label1;
    }
}