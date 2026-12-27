namespace Matematik_koşusu_oyunu
{
    class Soru
    {
        public string Metin { get; }
        public int Cevap { get; }
        public Soru(string metin, int cevap)
        {
            Metin = metin;
            Cevap = cevap;
        }
    }
}