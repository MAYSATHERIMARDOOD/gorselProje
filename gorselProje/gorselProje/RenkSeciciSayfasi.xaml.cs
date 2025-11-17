using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Graphics;

namespace gorselProje
{
    public partial class RenkSeciciSayfasi : ContentPage
    {
        public RenkSeciciSayfasi()
        {
            InitializeComponent();
            // Başlangıçta çalıştırmak için
            RgbSlider_ValueChanged(null, null);
        }

        private void RgbSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            // Değerleri tam sayıya yuvarla
            int red = (int)RedSlider.Value;
            int green = (int)GreenSlider.Value;
            int blue = (int)BlueSlider.Value;

            // Etiketleri güncelle
            RedLabel.Text = red.ToString();
            GreenLabel.Text = green.ToString();
            BlueLabel.Text = blue.ToString();

            // Rengi oluştur
            Color newColor = Color.FromRgb(red, green, blue);

            // Hata çözümü: ToHex() direkt çağrıldı. (En güvenilir yöntem)
            // #RRGGBB formatında Hex kodu alır.
            string hexCode = newColor.ToHex().ToUpper();

            HexCodeLabel.Text = hexCode;

            // Sayfanın arka planını dinamik olarak değiştir
            BackgroundColor = newColor;
        }

        private async void KopyalaButton_Clicked(object sender, EventArgs e)
        {
            string renkKodu = HexCodeLabel.Text;
            await Clipboard.SetTextAsync(renkKodu);
            await DisplayAlert("Kopyalandı", $"{renkKodu} panoya kopyalandı.", "OK");
        }

        private void RandomButton_Clicked(object sender, EventArgs e)
        {
            Random random = new Random();
            RedSlider.Value = random.Next(0, 256);
            GreenSlider.Value = random.Next(0, 256);
            BlueSlider.Value = random.Next(0, 256);
        }
    }
}