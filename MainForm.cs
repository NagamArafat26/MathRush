namespace Matematik_koşusu_oyunu
{
    public partial class MainForm : Form
    {
        private string _kullanici;

        public MainForm(string kullanici)
        {
            InitializeComponent();
            _kullanici = kullanici;
            btnOyna.Click += OyunAc;
            mnuYeniOyun.Click += OyunAc;
            btnSkorlar.Click += SkorlariAc;
            mnuSkorlar.Click += SkorlariAc;
            mnuHakkinda.Click += Hakkinda;
            mnuCikis.Click += Cikis;
            BilgileriGoster();
        }

        private void BilgileriGoster()
        {
            lblHosgeldin.Text = $"Welcome, {_kullanici}";
            lblEnIyi.Text = $"Best score: {Veritabani.EnIyiSkor(_kullanici)}";
        }

        private void OyunAc(object? sender, EventArgs e)
        {
            GameForm oyun = new GameForm(_kullanici, 1);
            oyun.ShowDialog();
            BilgileriGoster();
        }

        private void SkorlariAc(object? sender, EventArgs e)
        {
            ScoresForm skorlar = new ScoresForm(_kullanici);
            skorlar.ShowDialog();
        }

        private void Hakkinda(object? sender, EventArgs e)
        {
            MessageBox.Show("Math Rush\nAnswer before the water runs out!\nMade by Nagham for Görsel Programlama.", "About");
        }

        private void Cikis(object? sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Do you want to exit?", "Exit", MessageBoxButtons.YesNo);
            if (cevap == DialogResult.Yes)
                this.Close();
        }
    }
}