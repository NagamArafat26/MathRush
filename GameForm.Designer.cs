namespace Matematik_koşusu_oyunu
{
    partial class GameForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblSeviye = new Label();
            lblPuan = new Label();
            lblSure = new Label();
            lblSoru = new Label();
            txtCevap = new TextBox();
            btnCevapla = new Button();
            lblMesaj = new Label();
            tmrSure = new System.Windows.Forms.Timer(components);
            btnSeviye1 = new Button();
            btnSeviye2 = new Button();
            btnSeviye3 = new Button();
            pnlSu = new Panel();
            lblKalp = new Label();
            picSaksi = new PictureBox();
            picYukleme = new PictureBox();
            tmrAnimasyon = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)picSaksi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picYukleme).BeginInit();
            SuspendLayout();
            // 
            // lblSeviye
            // 
            lblSeviye.AutoSize = true;
            lblSeviye.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSeviye.Location = new Point(162, 276);
            lblSeviye.Name = "lblSeviye";
            lblSeviye.Size = new Size(101, 31);
            lblSeviye.TabIndex = 0;
            lblSeviye.Text = "Seviye: 1";
            lblSeviye.Visible = false;
            // 
            // lblPuan
            // 
            lblPuan.BackColor = Color.FromArgb(36, 50, 92);
            lblPuan.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPuan.ForeColor = Color.White;
            lblPuan.Location = new Point(75, 565);
            lblPuan.Name = "lblPuan";
            lblPuan.Size = new Size(250, 44);
            lblPuan.TabIndex = 1;
            lblPuan.Text = "Puan: 0";
            lblPuan.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSure
            // 
            lblSure.Font = new Font("Segoe UI Semibold", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSure.ForeColor = Color.White;
            lblSure.Location = new Point(455, 408);
            lblSure.Name = "lblSure";
            lblSure.Size = new Size(70, 40);
            lblSure.TabIndex = 2;
            lblSure.Text = "10";
            lblSure.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSoru
            // 
            lblSoru.Font = new Font("Segoe UI", 34.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSoru.ForeColor = Color.White;
            lblSoru.Location = new Point(61, 164);
            lblSoru.Name = "lblSoru";
            lblSoru.Size = new Size(483, 73);
            lblSoru.TabIndex = 3;
            lblSoru.Text = "58 + 96 = ?";
            lblSoru.Click += lblSoru_Click;
            // 
            // txtCevap
            // 
            txtCevap.BackColor = Color.FromArgb(17, 26, 54);
            txtCevap.BorderStyle = BorderStyle.None;
            txtCevap.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCevap.ForeColor = Color.White;
            txtCevap.Location = new Point(95, 263);
            txtCevap.Name = "txtCevap";
            txtCevap.Size = new Size(179, 54);
            txtCevap.TabIndex = 4;
            txtCevap.TextAlign = HorizontalAlignment.Center;
            // 
            // btnCevapla
            // 
            btnCevapla.BackgroundImage = Properties.Resources.buton_submit;
            btnCevapla.BackgroundImageLayout = ImageLayout.Stretch;
            btnCevapla.FlatAppearance.BorderColor = Color.FromArgb(26, 37, 71);
            btnCevapla.FlatAppearance.BorderSize = 0;
            btnCevapla.FlatStyle = FlatStyle.Flat;
            btnCevapla.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCevapla.ForeColor = Color.FromArgb(61, 18, 32);
            btnCevapla.Location = new Point(309, 255);
            btnCevapla.Name = "btnCevapla";
            btnCevapla.Size = new Size(191, 70);
            btnCevapla.TabIndex = 5;
            btnCevapla.Text = "Cevapla";
            btnCevapla.UseVisualStyleBackColor = true;
            btnCevapla.Click += btnCevapla_Click;
            // 
            // lblMesaj
            // 
            lblMesaj.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMesaj.Location = new Point(33, 320);
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Size = new Size(504, 38);
            lblMesaj.TabIndex = 6;
            lblMesaj.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tmrSure
            // 
            tmrSure.Interval = 1000;
            tmrSure.Tick += tmrSure_Tick;
            // 
            // btnSeviye1
            // 
            btnSeviye1.BackColor = Color.FromArgb(26, 37, 71);
            btnSeviye1.BackgroundImageLayout = ImageLayout.Stretch;
            btnSeviye1.FlatAppearance.BorderSize = 0;
            btnSeviye1.FlatStyle = FlatStyle.Flat;
            btnSeviye1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnSeviye1.ForeColor = Color.FromArgb(74, 21, 38);
            btnSeviye1.Location = new Point(42, 15);
            btnSeviye1.Name = "btnSeviye1";
            btnSeviye1.Size = new Size(165, 130);
            btnSeviye1.TabIndex = 7;
            btnSeviye1.Text = "Level 1";
            btnSeviye1.UseVisualStyleBackColor = false;
            // 
            // btnSeviye2
            // 
            btnSeviye2.BackColor = Color.FromArgb(26, 37, 71);
            btnSeviye2.BackgroundImageLayout = ImageLayout.Stretch;
            btnSeviye2.FlatAppearance.BorderSize = 0;
            btnSeviye2.FlatStyle = FlatStyle.Flat;
            btnSeviye2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnSeviye2.ForeColor = Color.FromArgb(18, 48, 90);
            btnSeviye2.Location = new Point(207, 15);
            btnSeviye2.Name = "btnSeviye2";
            btnSeviye2.Size = new Size(165, 130);
            btnSeviye2.TabIndex = 8;
            btnSeviye2.Text = "Level 2";
            btnSeviye2.UseVisualStyleBackColor = false;
            // 
            // btnSeviye3
            // 
            btnSeviye3.BackColor = Color.FromArgb(26, 37, 71);
            btnSeviye3.BackgroundImageLayout = ImageLayout.Stretch;
            btnSeviye3.FlatAppearance.BorderSize = 0;
            btnSeviye3.FlatStyle = FlatStyle.Flat;
            btnSeviye3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            btnSeviye3.ForeColor = Color.FromArgb(43, 28, 92);
            btnSeviye3.Location = new Point(372, 15);
            btnSeviye3.Name = "btnSeviye3";
            btnSeviye3.Size = new Size(165, 130);
            btnSeviye3.TabIndex = 9;
            btnSeviye3.Text = "Level 3";
            btnSeviye3.UseVisualStyleBackColor = false;
            // 
            // pnlSu
            // 
            pnlSu.BackColor = Color.FromArgb(17, 26, 54);
            pnlSu.BackgroundImageLayout = ImageLayout.None;
            pnlSu.Location = new Point(120, 412);
            pnlSu.Name = "pnlSu";
            pnlSu.Size = new Size(328, 33);
            pnlSu.TabIndex = 10;
            // 
            // lblKalp
            // 
            lblKalp.BackColor = Color.FromArgb(36, 50, 92);
            lblKalp.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblKalp.ForeColor = Color.FromArgb(255, 141, 132);
            lblKalp.Location = new Point(595, 565);
            lblKalp.Name = "lblKalp";
            lblKalp.Size = new Size(360, 44);
            lblKalp.TabIndex = 11;
            lblKalp.Text = "♥♥♥";
            lblKalp.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picSaksi
            // 
            picSaksi.Location = new Point(550, 10);
            picSaksi.Name = "picSaksi";
            picSaksi.Size = new Size(450, 540);
            picSaksi.SizeMode = PictureBoxSizeMode.StretchImage;
            picSaksi.TabIndex = 12;
            picSaksi.TabStop = false;
            // 
            // picYukleme
            // 
            picYukleme.Location = new Point(0, 180);
            picYukleme.Name = "picYukleme";
            picYukleme.Size = new Size(1000, 445);
            picYukleme.SizeMode = PictureBoxSizeMode.StretchImage;
            picYukleme.TabIndex = 13;
            picYukleme.TabStop = false;
            // 
            // tmrAnimasyon
            // 
            tmrAnimasyon.Interval = 70;
            // 
            // GameForm
            // 
            AcceptButton = btnCevapla;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(26, 37, 71);
            BackgroundImage = Properties.Resources.arka;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1000, 625);
            Controls.Add(picSaksi);
            Controls.Add(lblKalp);
            Controls.Add(pnlSu);
            Controls.Add(btnSeviye3);
            Controls.Add(btnSeviye2);
            Controls.Add(btnSeviye1);
            Controls.Add(lblMesaj);
            Controls.Add(btnCevapla);
            Controls.Add(txtCevap);
            Controls.Add(lblSoru);
            Controls.Add(lblSure);
            Controls.Add(lblPuan);
            Controls.Add(lblSeviye);
            Controls.Add(picYukleme);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "GameForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Matematik koşusu";
            FormClosing += GameForm_FormClosing;
            ((System.ComponentModel.ISupportInitialize)picSaksi).EndInit();
            ((System.ComponentModel.ISupportInitialize)picYukleme).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSeviye;
        private Label lblPuan;
        private Label lblSure;
        private Label lblSoru;
        private TextBox txtCevap;
        private Button btnCevapla;
        private Label lblMesaj;
        private System.Windows.Forms.Timer tmrSure;
        private Button btnSeviye1;
        private Button btnSeviye2;
        private Button btnSeviye3;
        private Panel pnlSu;
        private Label lblKalp;
        private PictureBox picSaksi;
        private PictureBox picYukleme;
        private System.Windows.Forms.Timer tmrAnimasyon;
    }
}
