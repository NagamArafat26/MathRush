namespace Matematik_koşusu_oyunu
{
    class Oyuncu
    {
        private int[] _soruPuani = { 50, 50, 50 };
        private int[] _cevaplanan = { 0, 0, 0 };
        private int[] _dogru = { 0, 0, 0 };
        private int[] _cicek = { 0, 0, 0 };
        private int _soruSayisi = 3;
        private int _enCokCicek = 5;   // saksıya en çok 5 çiçek sığar

        public string Ad { get; }
        public int Puan { get; private set; }
        public int Seviye { get; private set; } = 1;

        public Oyuncu(string ad, int seviye)
        {
            Ad = ad;
            Seviye = seviye;
        }

        public void SeviyeSec(int seviye)
        {
            Seviye = seviye;
        }

        public void DogruCevap()
        {
            Puan += _soruPuani[Seviye - 1];
            _cevaplanan[Seviye - 1]++;
            _dogru[Seviye - 1]++;
            if (_cicek[Seviye - 1] < _enCokCicek)
                _cicek[Seviye - 1]++;
        }

        public void YanlisCevap()
        {
            _cevaplanan[Seviye - 1]++;
            if (_cicek[Seviye - 1] > 0)
                _cicek[Seviye - 1]--;
        }

        public int Cicek()
        {
            return _cicek[Seviye - 1];
        }

        public int Dogru()
        {
            return _dogru[Seviye - 1];
        }

        // Seviye 1 hep açık. Diğerleri, önceki seviyenin soruları bitince açılır.
        public bool SeviyeAcik(int seviye)
        {
            return seviye == 1 || _cevaplanan[seviye - 2] == _soruSayisi;
        }

        public bool SeviyeBitti()
        {
            return _cevaplanan[Seviye - 1] == _soruSayisi;
        }

        public bool OyunBitti()
        {
            return _cevaplanan[0] + _cevaplanan[1] + _cevaplanan[2] == 3 * _soruSayisi;
        }

        public string Sonuc()
        {
            // Bütün cevaplar doğruysa kazanır: her soru için 50 + 50 + 50 = 150 puan
            return Puan == _soruSayisi * 150 ? "You won!" : "You lost!";
        }
    }
}