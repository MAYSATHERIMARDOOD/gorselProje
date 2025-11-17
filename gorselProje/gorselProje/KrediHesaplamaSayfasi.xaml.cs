namespace gorselProje
{
    public partial class KrediHesaplamaSayfasi : ContentPage
    {
        public KrediHesaplamaSayfasi()
        {
            InitializeComponent();
            // Başlangıçta Slider değerini Label'a yansıtmak
            VadeSlider_ValueChanged(this, null);
        }

        // Vade Slider'ı her değiştiğinde Label'ı günceller
        private void VadeSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            // Slider değeri 0 ondalık basamakla gösterilir.
            VadeLabel.Text = $"{VadeSlider.Value:F0} Ay";
        }

        private async void HesaplaButton_Clicked(object sender, EventArgs e)
        {
            // 1. Validasyonlar
            if (!double.TryParse(TutarEntry.Text, out double krediTutari) || krediTutari <= 0)
            {
                await DisplayAlert("Hata", "Lütfen geçerli (pozitif) bir Kredi Tutarı giriniz.", "Tamam");
                return;
            }
            if (!double.TryParse(FaizOraniEntry.Text, out double yillikFaizOrani) || yillikFaizOrani <= 0)
            {
                await DisplayAlert("Hata", "Lütfen geçerli (pozitif) bir Faiz Oranı giriniz.", "Tamam");
                return;
            }
            if (KrediTuruPicker.SelectedItem == null)
            {
                await DisplayAlert("Hata", "Lütfen bir Kredi Türü seçiniz.", "Tamam");
                return;
            }

            double vadeAy = VadeSlider.Value;
            string krediTuru = KrediTuruPicker.SelectedItem.ToString();

            // 2. Vergi Oranları (Ödev Notlarına Göre)
            // İhtiyaç ve Taşıt Kredisi için KKDF %15, BSMV %5 alınmıştır.
            double kkdfOran = 0;
            double bsmvOran = 0;

            if (krediTuru == "İhtiyaç Kredisi" || krediTuru == "Taşıt Kredisi")
            {
                kkdfOran = 0.15;
                bsmvOran = 0.05;
            }
            // Konut Kredisi için genellikle vergiler 0'dır, bu nedenle varsayılan olarak 0 bırakıldı.

            // 3. Aylık Faiz Oranı Hesaplama
            double aylikBasitFaizOrani = (yillikFaizOrani / 100) / 12;

            // Ödevdeki brüt faiz formülünü uygulamak için:
            double brutAylikFaizOrani = aylikBasitFaizOrani * (1 + bsmvOran + kkdfOran);

            // 4. Aylık Taksit Hesaplama (Mortgage Formülü)
            double taksit;

            try
            {
                // Math.Pow(1 + brutFaiz, Vade) * brutFaiz
                double pay = brutAylikFaizOrani * Math.Pow(1 + brutAylikFaizOrani, vadeAy);
                // Math.Pow(1 + brutFaiz, Vade) - 1
                double payda = Math.Pow(1 + brutAylikFaizOrani, vadeAy) - 1;

                taksit = (pay / payda) * krediTutari;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", $"Hesaplama yapılırken bir hata oluştu: {ex.Message}", "Tamam");
                return;
            }

            // 5. Sonuç Hesaplama
            double toplamOdeme = taksit * vadeAy;
            double toplamFaiz = toplamOdeme - krediTutari;

            // 6. Sonuçları Ekrana Yazma
            // N2 formatı: Para birimi, 2 ondalık basamak
            AylikTaksitLabel.Text = $"{taksit:N2} TL";
            ToplamOdemeLabel.Text = $"{toplamOdeme:N2} TL";
            ToplamFaizLabel.Text = $"{toplamFaiz:N2} TL";
        }
    }
}