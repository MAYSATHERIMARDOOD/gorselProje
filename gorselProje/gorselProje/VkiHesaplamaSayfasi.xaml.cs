using Microsoft.Maui.Graphics; // Colors sınıfı için gerekli (Xamarin hatası çözümü)

namespace gorselProje
{
    public partial class VkiHesaplamaSayfasi : ContentPage
    {
        public VkiHesaplamaSayfasi()
        {
            InitializeComponent();
            Slider_ValueChanged(null, null);
        }

        private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            double kilo = KiloSlider.Value;
            double boyCm = BoySlider.Value;

            KiloLabel.Text = $"{kilo:F1} kg";
            BoyLabel.Text = $"{boyCm:F1} cm";

            double boyM = boyCm / 100.0;
            double vki = 0.0;

            if (boyM > 0)
            {
                vki = kilo / (boyM * boyM);
            }

            VkiDegerLabel.Text = $"{vki:N2}";

            string durum;
            Color renk; // Microsoft.Maui.Graphics.Color kullanıldı

            // VKİ Sınıflandırması
            if (vki < 16)
            {
                durum = "İleri Düzeyde Zayıf";
                renk = Colors.Red;
            }
            else if (vki >= 16 && vki <= 16.99)
            {
                durum = "Orta Düzeyde Zayıf";
                renk = Colors.Orange;
            }
            else if (vki >= 17 && vki <= 18.49)
            {
                durum = "Hafif Düzeyde Zayıf";
                renk = Colors.YellowGreen;
            }
            else if (vki >= 18.50 && vki <= 24.9)
            {
                durum = "Normal Kilolu";
                renk = Colors.Green;
            }
            else if (vki >= 25 && vki <= 29.99)
            {
                durum = "Hafif Şiman / Fazla Kilolu";
                renk = Colors.Orange;
            }
            else if (vki >= 30 && vki <= 34.99)
            {
                durum = "1. Derecede Obez";
                renk = Colors.Red;
            }
            else if (vki >= 35 && vki <= 39.99)
            {
                durum = "2. Derecede Obez";
                renk = Colors.DarkRed;
            }
            else // vki > 40
            {
                durum = "3. Derecede Obez / Morbid Obez";
                renk = Colors.DarkRed;
            }

            VkiDurumLabel.Text = durum;
            VkiDurumLabel.TextColor = renk;
        }
    }
}