namespace Matematik_koşusu_oyunu
{
    public partial class GameForm : Form
    {
        private Oyuncu _oyuncu;
        private SoruUretici _uretici = new SoruUretici();
        private Soru _soru = new Soru("", 0);
        private int _kalan;
        private int _suGenislik;
        private string _animasyon = "";
        private int _kare;
        private int _sonKare;

        public GameForm(string kullanici, int seviye)
        {
            InitializeComponent();
            btnSeviye1.Click += btnSeviye1_Click;
            btnSeviye2.Click += btnSeviye2_Click;
            btnSeviye3.Click += btnSeviye3_Click;
            tmrAnimasyon.Tick += tmrAnimasyon_Tick;
            _suGenislik = pnlSu.Width;
            _oyuncu = new Oyuncu(kullanici, seviye);
            SeviyeAc(seviye);
        }

        // ---------- Seviyeler ----------
        private void btnSeviye1_Click(object? sender, EventArgs e)
        {
            SeviyeAc(1);
        }

        private void btnSeviye2_Click(object? sender, EventArgs e)
        {
            SeviyeAc(2);
        }

        private void btnSeviye3_Click(object? sender, EventArgs e)
        {
            SeviyeAc(3);
        }

        private void SeviyeAc(int seviye)
        {
            if (!_oyuncu.SeviyeAcik(seviye))
            {
                lblMesaj.Text = $"Finish Level {seviye - 1} first";
                lblMesaj.ForeColor = Color.LightCoral;
                return;
            }
            tmrSure.Stop();
            _oyuncu.SeviyeSec(seviye);
            lblSoru.Text = "";
            lblMesaj.Text = "";
            BilgileriGoster();
            picSaksi.Visible = false;
            picYukleme.Visible = true;
            picYukleme.BringToFront();
            Oynat("yukleme", 20);
        }

        // ---------- Animasyon ----------
        private void Oynat(string animasyon, int kareSayisi)
        {
            btnCevapla.Enabled = false;
            _animasyon = animasyon;
            _kare = 0;
            _sonKare = kareSayisi;
            tmrAnimasyon.Start();
        }

        private void tmrAnimasyon_Tick(object? sender, EventArgs e)
        {
            if (_kare < _sonKare)
            {
                if (_animasyon == "yukleme")
                    picYukleme.Load(Resim($"yukleme_{_kare}"));
                else
                    picSaksi.Load(Resim($"{_animasyon}_{_kare}"));
                _kare++;
                return;
            }
            tmrAnimasyon.Stop();
            picYukleme.Visible = false;
            picSaksi.Visible = true;
            Devam();
        }

        private string Resim(string ad)
        {
            return Path.Combine(Application.StartupPath, "resimler", ad + ".png");
        }

        // ---------- Sorular ----------
        private void Devam()
        {
            picSaksi.Load(Resim($"saksi_{_oyuncu.Cicek()}"));
            if (_oyuncu.OyunBitti())
            {
                Veritabani.SkorKaydet(_oyuncu.Ad, _oyuncu.Puan, _oyuncu.Sonuc());
                MessageBox.Show($"{_oyuncu.Sonuc()} Score: {_oyuncu.Puan}");
                this.Close();
                return;
            }
            if (_oyuncu.SeviyeBitti())
            {
                SeviyeAc(_oyuncu.Seviye + 1);
                return;
            }
            YeniSoru();
        }

        private void YeniSoru()
        {
            _soru = _uretici.Uret(_oyuncu.Seviye);
            lblSoru.Text = _soru.Metin;
            _kalan = SureVer(_oyuncu.Seviye);
            SureGoster();
            btnCevapla.Enabled = true;
            txtCevap.Text = "";
            txtCevap.Focus();
            tmrSure.Start();
        }

        private void btnCevapla_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCevap.Text, out int cevap))
            {
                lblMesaj.Text = "Type a number";
                lblMesaj.ForeColor = Color.LightCoral;
                return;
            }
            if (cevap == _soru.Cevap)
                Dogru();
            else
                Yanlis("Wrong!");
        }

        private void Dogru()
        {
            tmrSure.Stop();
            _oyuncu.DogruCevap();
            lblMesaj.Text = $"Correct! {_soru.Metin} = {_soru.Cevap}";
            lblMesaj.ForeColor = Color.LightGreen;
            BilgileriGoster();
            Oynat($"dogru_{_oyuncu.Cicek() - 1}", 12);
        }

        private void Yanlis(string mesaj)
        {
            tmrSure.Stop();
            int cicek = _oyuncu.Cicek();
            _oyuncu.YanlisCevap();
            lblMesaj.Text = $"{mesaj} {_soru.Metin} = {_soru.Cevap}";
            lblMesaj.ForeColor = Color.LightCoral;
            BilgileriGoster();
            Oynat($"yanlis_{cicek}", 12);
        }

        private void BilgileriGoster()
        {
            lblPuan.Text = $"{_oyuncu.Puan} points";
            lblKalp.Text = new string('♥', _oyuncu.Dogru());
            btnSeviye1.BackgroundImage = Image.FromFile(Kutu(1));
            btnSeviye2.BackgroundImage = Image.FromFile(Kutu(2));
            btnSeviye3.BackgroundImage = Image.FromFile(Kutu(3));
        }

        private string Kutu(int seviye)
        {
            if (!_oyuncu.SeviyeAcik(seviye))
                return Resim($"seviye{seviye}_kilitli");
            if (_oyuncu.Seviye == seviye)
                return Resim($"seviye{seviye}_secili");
            return Resim($"seviye{seviye}");
        }

        // ---------- Süre ----------
        private void SureGoster()
        {
            lblSure.Text = _kalan.ToString();
            pnlSu.Width = _suGenislik * _kalan / SureVer(_oyuncu.Seviye);
            if (_kalan <= 3)
            {
                pnlSu.BackgroundImage = Image.FromFile(Resim("su_kirmizi"));
                lblSure.ForeColor = Color.LightCoral;
            }
            else
            {
                pnlSu.BackgroundImage = Image.FromFile(Resim("su"));
                lblSure.ForeColor = Color.White;
            }
        }

        private void tmrSure_Tick(object sender, EventArgs e)
        {
            _kalan--;
            SureGoster();
            if (_kalan <= 0)
                Yanlis("Time is up!");
        }

        private int SureVer(int seviye)
        {
            switch (seviye)
            {
                case 1:
                    return 10;
                case 2:
                    return 20;
                default:
                    return 30;
            }
        }

        private void GameForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrSure.Stop();
            tmrAnimasyon.Stop();
        }

        private void lblSoru_Click(object sender, EventArgs e)
        {

        }
    }
}