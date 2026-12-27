namespace Matematik_koşusu_oyunu
{
    class SoruUretici
    {
        private Random _rnd = new Random();

        public Soru Uret(int seviye)
        {
            int a = _rnd.Next(10, 100);
            int b = _rnd.Next(2, 13);
            switch (seviye)
            {
                case 1:
                    int toplanan = _rnd.Next(10, 100);
                    return new Soru($"{a} + {toplanan}", a + toplanan);
                case 2:
                    int c = _rnd.Next(2, 13);
                    return new Soru($"{a} + {b} × {c}", a + b * c);
                default:
                    int d = _rnd.Next(2, 10);
                    int cikan = _rnd.Next(10, a + 1);
                    return new Soru($"{a} + {b} × {d} - {cikan}", a + b * d - cikan);
            }
        }
    }
}