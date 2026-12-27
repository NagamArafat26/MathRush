namespace Matematik_koşusu_oyunu
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            txtKullanici.MaxLength = 12;
            btnKaydet.Click += Kaydet;
            btnIptal.Click += Iptal;
        }

        private void Kaydet(object? sender, EventArgs e)
        {
            string ad = txtKullanici.Text.Trim();
            if (ad == "" || txtSifre.Text == "" || txtSifreTekrar.Text == "")
            {
                MessageBox.Show("Please fill in all the boxes.");
                return;
            }
            if (txtSifre.Text != txtSifreTekrar.Text)
            {
                MessageBox.Show("The two passwords are not the same.");
                return;
            }
            if (Veritabani.KullaniciVar(ad))
            {
                MessageBox.Show("This username is taken. Choose another one.");
                return;
            }
            Veritabani.KullaniciEkle(ad, txtSifre.Text);
            MessageBox.Show("You are signed up! Now log in.");
            this.Close();
        }

        private void Iptal(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}