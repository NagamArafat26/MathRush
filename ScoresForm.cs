using System.Windows.Forms.DataVisualization.Charting;

namespace Matematik_koşusu_oyunu
{
    public partial class ScoresForm : Form
    {
        private string _kullanici;
        private List<string[]> _skorlar;

        public ScoresForm(string kullanici)
        {
            InitializeComponent();
            _kullanici = kullanici;
            _skorlar = Veritabani.Skorlar(kullanici);
            btnDosya.Click += DosyayaKaydet;
            ListeyiDoldur();
            GrafikCiz();
        }

        private void ListeyiDoldur()
        {
            lvSkorlar.Columns.Clear();
            lvSkorlar.Columns.Add("Date", 287);
            lvSkorlar.Columns.Add("Score", 287);
            lvSkorlar.Columns.Add("Result", 160);
            foreach (string[] skor in _skorlar)
                lvSkorlar.Items.Add(new ListViewItem(skor));
            if (_skorlar.Count > 0)
                lblOzet.Text = $"{_skorlar.Count} games, best {Veritabani.EnIyiSkor(_kullanici)}";
        }

        // Son 10 oyun, soldan sağa eskiden yeniye
        private void GrafikCiz()
        {
            Color zemin = Color.FromArgb(236, 228, 250);
            Color yazi = Color.FromArgb(43, 35, 80);
            Color[] renkler = { Color.FromArgb(201, 182, 251), Color.FromArgb(255, 179, 196), Color.FromArgb(169, 210, 255) };

            Chart grafik = new Chart();
            grafik.Dock = DockStyle.Fill;
            grafik.BackColor = zemin;

            ChartArea alan = new ChartArea("alan");
            alan.BackColor = zemin;
            alan.AxisX.MajorGrid.Enabled = false;
            alan.AxisX.MajorTickMark.Enabled = false;
            alan.AxisX.LineColor = yazi;
            alan.AxisX.LabelStyle.ForeColor = yazi;
            alan.AxisX.Interval = 1;
            alan.AxisY.Enabled = AxisEnabled.False;
            alan.AxisY.Minimum = 0;
            alan.AxisY.Maximum = Math.Max(100, Veritabani.EnIyiSkor(_kullanici)) * 1.2;
            grafik.ChartAreas.Add(alan);

            Series seri = new Series("Score");
            seri.ChartType = SeriesChartType.Line;
            seri.Color = yazi;
            seri.BorderWidth = 3;
            seri.MarkerStyle = MarkerStyle.Circle;
            seri.MarkerSize = 14;
            seri.IsXValueIndexed = true;
            seri.IsValueShownAsLabel = true;
            seri.LabelForeColor = yazi;
            grafik.Series.Add(seri);

            int adet = Math.Min(10, _skorlar.Count);
            for (int i = adet - 1; i >= 0; i--)
            {
                int nokta = seri.Points.AddXY(adet - i, int.Parse(_skorlar[i][1]));
                seri.Points[nokta].MarkerColor = renkler[nokta % 3];
            }
            pnlGrafik.Controls.Add(grafik);
        }

        private void DosyayaKaydet(object? sender, EventArgs e)
        {
            SaveFileDialog pencere = new SaveFileDialog();
            pencere.Filter = "Text file|*.txt";
            pencere.FileName = "scores.txt";
            if (pencere.ShowDialog() != DialogResult.OK)
                return;
            DosyayaYaz(pencere.FileName);
            MessageBox.Show("Saved!");
        }

        private void DosyayaYaz(string yol)
        {
            using StreamWriter yazici = new StreamWriter(yol);
            yazici.WriteLine($"Math Rush scores of {_kullanici}");
            foreach (string[] skor in _skorlar)
                yazici.WriteLine($"{skor[0]}   {skor[1]} points   {skor[2]}");
        }
    }
}