namespace Matematik_koşusu_oyunu
{
    partial class RegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtKullanici = new TextBox();
            txtSifre = new TextBox();
            txtSifreTekrar = new TextBox();
            btnKaydet = new Button();
            btnIptal = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.FromArgb(255, 246, 238);
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(43, 35, 80);
            label1.Location = new Point(138, 119);
            label1.Name = "label1";
            label1.Size = new Size(300, 51);
            label1.TabIndex = 0;
            label1.Text = "Sign up";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(255, 246, 238);
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(75, 68, 112);
            label2.Location = new Point(108, 189);
            label2.Name = "label2";
            label2.Size = new Size(97, 25);
            label2.TabIndex = 1;
            label2.Text = "Username";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(255, 246, 238);
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(75, 68, 112);
            label3.Location = new Point(108, 275);
            label3.Name = "label3";
            label3.Size = new Size(92, 25);
            label3.TabIndex = 2;
            label3.Text = "Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(255, 246, 238);
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(75, 68, 112);
            label4.Location = new Point(108, 361);
            label4.Name = "label4";
            label4.Size = new Size(157, 25);
            label4.TabIndex = 3;
            label4.Text = "Repeat password";
            // 
            // txtKullanici
            // 
            txtKullanici.BackColor = Color.FromArgb(236, 228, 250);
            txtKullanici.BorderStyle = BorderStyle.None;
            txtKullanici.Font = new Font("Segoe UI", 13.2000008F);
            txtKullanici.ForeColor = Color.FromArgb(43, 35, 80);
            txtKullanici.Location = new Point(128, 227);
            txtKullanici.Name = "txtKullanici";
            txtKullanici.Size = new Size(320, 30);
            txtKullanici.TabIndex = 4;
            // 
            // txtSifre
            // 
            txtSifre.BackColor = Color.FromArgb(236, 228, 250);
            txtSifre.BorderStyle = BorderStyle.None;
            txtSifre.Font = new Font("Segoe UI", 13.2000008F);
            txtSifre.ForeColor = Color.FromArgb(43, 35, 80);
            txtSifre.Location = new Point(128, 313);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(320, 30);
            txtSifre.TabIndex = 5;
            // 
            // txtSifreTekrar
            // 
            txtSifreTekrar.BackColor = Color.FromArgb(236, 228, 250);
            txtSifreTekrar.BorderStyle = BorderStyle.None;
            txtSifreTekrar.Font = new Font("Segoe UI", 13.2000008F);
            txtSifreTekrar.ForeColor = Color.FromArgb(43, 35, 80);
            txtSifreTekrar.Location = new Point(128, 399);
            txtSifreTekrar.Name = "txtSifreTekrar";
            txtSifreTekrar.Size = new Size(320, 30);
            txtSifreTekrar.TabIndex = 6;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(255, 246, 238);
            btnKaydet.BackgroundImage = Properties.Resources.buton_pembe_kucuk;
            btnKaydet.BackgroundImageLayout = ImageLayout.Stretch;
            btnKaydet.FlatAppearance.BorderColor = Color.FromArgb(255, 246, 238);
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold);
            btnKaydet.ForeColor = Color.FromArgb(74, 21, 38);
            btnKaydet.Location = new Point(105, 472);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Padding = new Padding(0, 0, 0, 10);
            btnKaydet.Size = new Size(175, 63);
            btnKaydet.TabIndex = 7;
            btnKaydet.Text = "Save";
            btnKaydet.UseVisualStyleBackColor = false;
            // 
            // btnIptal
            // 
            btnIptal.BackColor = Color.FromArgb(255, 246, 238);
            btnIptal.BackgroundImage = (Image)resources.GetObject("btnIptal.BackgroundImage");
            btnIptal.BackgroundImageLayout = ImageLayout.Stretch;
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.FlatStyle = FlatStyle.Flat;
            btnIptal.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold);
            btnIptal.ForeColor = Color.FromArgb(18, 48, 90);
            btnIptal.Location = new Point(295, 472);
            btnIptal.Name = "btnIptal";
            btnIptal.Padding = new Padding(0, 0, 0, 10);
            btnIptal.Size = new Size(175, 63);
            btnIptal.TabIndex = 8;
            btnIptal.Text = "Cancel";
            btnIptal.UseVisualStyleBackColor = false;
            // 
            // RegisterForm
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.kayit;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(575, 673);
            Controls.Add(btnIptal);
            Controls.Add(btnKaydet);
            Controls.Add(txtSifreTekrar);
            Controls.Add(txtSifre);
            Controls.Add(txtKullanici);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sign up";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtKullanici;
        private TextBox txtSifre;
        private TextBox txtSifreTekrar;
        private Button btnKaydet;
        private Button btnIptal;
    }
}