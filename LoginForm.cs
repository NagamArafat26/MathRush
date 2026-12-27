namespace Matematik_koşusu_oyunu
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            btnGiris.Click += GirisYap;
            btnKayit.Click += KayitAc;
        }

        private void GirisYap(object? sender, EventArgs e)
        {
            string ad = txtKullanici.Text.Trim();
            if (ad == "" || txtSifre.Text == "")
            {
                MessageBox.Show("Please write your username and password.");
                return;
            }
            if (!Veritabani.GirisDogru(ad, txtSifre.Text))
            {
                MessageBox.Show("Wrong username or password.");
                return;
            }
            // Kullanıcı adı MainForm'a gönderilir
            this.Hide();
            MainForm menu = new MainForm(ad);
            menu.ShowDialog();
            this.Close();
        }

        private void KayitAc(object? sender, EventArgs e)
        {
            RegisterForm kayit = new RegisterForm();
            kayit.ShowDialog();
        }
    }
}