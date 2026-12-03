namespace Odev2.Sayfalar;

public partial class RenkSayfasi : ContentPage
{
    // Rastgele renk için sayı üreteci
    private readonly Random rastgele = new Random();

    // Ekranda gösterilen ve panoya kopyalanan renk kodu (#RRGGBB)
    private string renkKodu = "";

    public RenkSayfasi()
    {
        InitializeComponent();

        // Başlangıç değerleriyle etiketleri, renk kodunu ve arka planı ayarla
        RengiGuncelle();
    }

    // Üç slider da bu olaya bağlı: herhangi biri değişince renk yeniden oluşturulur
    private void RenkDegisti(object? sender, ValueChangedEventArgs e)
    {
        RengiGuncelle();
    }

    private void RengiGuncelle()
    {
        int kirmizi = (int)Math.Round(sldKirmizi.Value);
        int yesil = (int)Math.Round(sldYesil.Value);
        int mavi = (int)Math.Round(sldMavi.Value);

        // Her slider'ın yanındaki değer etiketi
        lblKirmizi.Text = kirmizi.ToString();
        lblYesil.Text = yesil.ToString();
        lblMavi.Text = mavi.ToString();

        // X2: sayıyı iki basamaklı onaltılık (hex) yazar. Örnek: 15 -> 0F, 255 -> FF
        renkKodu = $"#{kirmizi:X2}{yesil:X2}{mavi:X2}";
        lblRenkKodu.Text = renkKodu;

        // Sayfanın arka planını oluşan renge boya
        BackgroundColor = Color.FromRgb(kirmizi, yesil, mavi);
    }

    // Kopyala: renk kodunu panoya kopyalar
    private async void KopyalaTiklandi(object? sender, EventArgs e)
    {
        try
        {
            await Clipboard.Default.SetTextAsync(renkKodu);
            await DisplayAlertAsync("Kopyalandı", $"{renkKodu} panoya kopyalandı.", "Tamam");
        }
        catch (Exception)
        {
            // Pano kullanılamazsa uygulama çökmesin, kullanıcıya bilgi verilsin
            await DisplayAlertAsync("Hata", "Renk kodu panoya kopyalanamadı.", "Tamam");
        }
    }

    // Rastgele Renk: üç slider'a 0-255 arasında rastgele değer verir
    private void RastgeleTiklandi(object? sender, EventArgs e)
    {
        // Next(0, 256): 0 ile 255 arası (256 dahil değil)
        sldKirmizi.Value = rastgele.Next(0, 256);
        sldYesil.Value = rastgele.Next(0, 256);
        sldMavi.Value = rastgele.Next(0, 256);

        // Value değişince ValueChanged olayı çalışır; etiketler, renk kodu ve arka plan kendiliğinden güncellenir
    }
}
