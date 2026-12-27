namespace Matematik_koşusu_oyunu
{
    partial class MainForm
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
            lblHosgeldin = new Label();
            lblEnIyi = new Label();
            btnOyna = new Button();
            btnSkorlar = new Button();
            menuStrip1 = new MenuStrip();
            mnuOyun = new ToolStripMenuItem();
            mnuSkorlar = new ToolStripMenuItem();
            mnuHakkinda = new ToolStripMenuItem();
            mnuCikis = new ToolStripMenuItem();
            mnuYeniOyun = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblHosgeldin
            // 
            lblHosgeldin.BackColor = Color.FromArgb(255, 246, 238);
            lblHosgeldin.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHosgeldin.ForeColor = Color.FromArgb(43, 35, 80);
            lblHosgeldin.Location = new Point(262, 190);
            lblHosgeldin.Name = "lblHosgeldin";
            lblHosgeldin.Size = new Size(480, 55);
            lblHosgeldin.TabIndex = 0;
            lblHosgeldin.Text = "Welcome!";
            lblHosgeldin.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblEnIyi
            // 
            lblEnIyi.BackColor = Color.FromArgb(255, 246, 238);
            lblEnIyi.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEnIyi.ForeColor = Color.FromArgb(123, 111, 168);
            lblEnIyi.Location = new Point(262, 248);
            lblEnIyi.Name = "lblEnIyi";
            lblEnIyi.Size = new Size(480, 34);
            lblEnIyi.TabIndex = 1;
            lblEnIyi.Text = "Best score: 0";
            lblEnIyi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnOyna
            // 
            btnOyna.BackColor = Color.FromArgb(255, 246, 238);
            btnOyna.BackgroundImage = Properties.Resources.buton_play;
            btnOyna.BackgroundImageLayout = ImageLayout.Stretch;
            btnOyna.FlatAppearance.BorderSize = 0;
            btnOyna.FlatStyle = FlatStyle.Flat;
            btnOyna.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOyna.ForeColor = Color.FromArgb(74, 21, 38);
            btnOyna.Location = new Point(325, 307);
            btnOyna.Name = "btnOyna";
            btnOyna.Padding = new Padding(0, 0, 0, 15);
            btnOyna.Size = new Size(350, 95);
            btnOyna.TabIndex = 2;
            btnOyna.Text = "Play";
            btnOyna.UseVisualStyleBackColor = false;
            // 
            // btnSkorlar
            // 
            btnSkorlar.BackColor = Color.FromArgb(255, 246, 238);
            btnSkorlar.BackgroundImage = Properties.Resources.buton_skor;
            btnSkorlar.BackgroundImageLayout = ImageLayout.Stretch;
            btnSkorlar.FlatAppearance.BorderSize = 0;
            btnSkorlar.FlatStyle = FlatStyle.Flat;
            btnSkorlar.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSkorlar.ForeColor = Color.FromArgb(18, 48, 90);
            btnSkorlar.Location = new Point(325, 415);
            btnSkorlar.Name = "btnSkorlar";
            btnSkorlar.Padding = new Padding(0, 0, 0, 15);
            btnSkorlar.Size = new Size(350, 70);
            btnSkorlar.TabIndex = 3;
            btnSkorlar.Text = "Scores";
            btnSkorlar.UseVisualStyleBackColor = false;
            // 
            // menuStrip1
            // 
            menuStrip1.AutoSize = false;
            menuStrip1.BackColor = Color.FromArgb(201, 182, 251);
            menuStrip1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuOyun, mnuSkorlar, mnuHakkinda, mnuCikis });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1000, 40);
            menuStrip1.TabIndex = 4;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuOyun
            // 
            mnuOyun.DropDownItems.AddRange(new ToolStripItem[] { mnuYeniOyun });
            mnuOyun.ForeColor = Color.FromArgb(43, 28, 92);
            mnuOyun.Name = "mnuOyun";
            mnuOyun.Size = new Size(75, 36);
            mnuOyun.Text = "Game";
            // 
            // mnuSkorlar
            // 
            mnuSkorlar.ForeColor = Color.FromArgb(43, 28, 92);
            mnuSkorlar.Name = "mnuSkorlar";
            mnuSkorlar.Size = new Size(81, 36);
            mnuSkorlar.Text = "Scores";
            // 
            // mnuHakkinda
            // 
            mnuHakkinda.ForeColor = Color.FromArgb(43, 28, 92);
            mnuHakkinda.Name = "mnuHakkinda";
            mnuHakkinda.Size = new Size(79, 36);
            mnuHakkinda.Text = "About";
            // 
            // mnuCikis
            // 
            mnuCikis.ForeColor = Color.FromArgb(43, 28, 92);
            mnuCikis.Name = "mnuCikis";
            mnuCikis.Size = new Size(58, 36);
            mnuCikis.Text = "Exit";
            // 
            // mnuYeniOyun
            // 
            mnuYeniOyun.Name = "mnuYeniOyun";
            mnuYeniOyun.Size = new Size(224, 30);
            mnuYeniOyun.Text = "New Game";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.ana;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1000, 625);
            Controls.Add(btnSkorlar);
            Controls.Add(btnOyna);
            Controls.Add(lblEnIyi);
            Controls.Add(lblHosgeldin);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Math Rush";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblHosgeldin;
        private Label lblEnIyi;
        private Button btnOyna;
        private Button btnSkorlar;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuOyun;
        private ToolStripMenuItem mnuYeniOyun;
        private ToolStripMenuItem mnuSkorlar;
        private ToolStripMenuItem mnuHakkinda;
        private ToolStripMenuItem mnuCikis;
    }
}