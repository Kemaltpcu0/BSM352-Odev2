using System.Globalization;

namespace Odev2.Sayfalar;

public partial class KrediSayfasi : ContentPage
{
    // Sonuçları Türkçe sayı biçiminde göstermek için 
    private readonly CultureInfo turkce = new CultureInfo("tr-TR");

    public KrediSayfasi()
    {
        InitializeComponent();
    }

    // Slider kaydırıldıkça seçilen vadeyi yanındaki etikette göster
    private void VadeDegisti(object? sender, ValueChangedEventArgs e)
    {
        int vade = (int)Math.Round(e.NewValue);
        lblVade.Text = $"{vade} ay";
    }

    // Hesapla butonu için önce girişleri kontrol et, sonra taksiti hesapla ve göster
    private async void HesaplaTiklandi(object? sender, EventArgs e)
    {
        // Eski sonuç ekranda kalıp yanlış anlaşılmasın
        lblTaksit.Text = "-";
        lblToplamOdeme.Text = "-";
        lblToplamFaiz.Text = "-";

        // 1) Kredi türü seçilmiş mi
        if (pckKrediTuru.SelectedIndex == -1)
        {
            await DisplayAlertAsync("Eksik bilgi", "Lütfen kredi türünü seçin.", "Tamam");
            return;
        }

        // 2) Kredi tutarı 0'dan küçük mü
        if (!SayiyaCevir(entTutar.Text, out double tutar) || tutar <= 0)
        {
            await DisplayAlertAsync("Hatalı giriş", "Kredi tutarı 0'dan büyük bir sayı olmalı.", "Tamam");
            entTutar.Focus();
            return;
        }

        // 3) Faiz oranı 0 ile 100 arasında mı
        if (!SayiyaCevir(entFaiz.Text, out double oran) || oran <= 0 || oran > 100)
        {
            await DisplayAlertAsync("Hatalı giriş", "Faiz oranı 0 ile 100 arasında bir sayı olmalı.", "Tamam");
            entFaiz.Focus();
            return;
        }

        // Vade slider'dan gelir; Minimum 1, Maximum 120 olduğu için hatalı olamaz
        int vade = (int)Math.Round(sldVade.Value);
        string krediTuru = (string)pckKrediTuru.SelectedItem;

        double taksit = AylikTaksitHesapla(krediTuru, tutar, oran, vade);
        double toplamOdeme = taksit * vade;
        double toplamFaiz = toplamOdeme - tutar;

        lblTaksit.Text = ParaBicimi(taksit);
        lblToplamOdeme.Text = ParaBicimi(toplamOdeme);
        lblToplamFaiz.Text = ParaBicimi(toplamFaiz);
    }

    // Ödevde verilen formül:
    //   brutFaiz = (Oran + Oran * BSMV + Oran * KKDF) / 100
    //   taksit   = ((1 + brutFaiz)^Vade * brutFaiz) / ((1 + brutFaiz)^Vade - 1) * Tutar
    // Oran aylık faiz oranıdır; KKDF ve BSMV vergileri kredi türüne göre değişir.
    private static double AylikTaksitHesapla(string krediTuru, double tutar, double oran, int vade)
    {
        double kkdf = 0;
        double bsmv = 0;

        switch (krediTuru)
        {
            case "İhtiyaç Kredisi":
                kkdf = 0.15;
                bsmv = 0.10;
                break;
            case "Taşıt Kredisi":
                kkdf = 0.15;
                bsmv = 0.05;
                break;
            case "Konut Kredisi":
                kkdf = 0;
                bsmv = 0;
                break;
            case "Ticari Kredi":
                kkdf = 0;
                bsmv = 0.05;
                break;
        }

        double brutFaiz = (oran + oran * bsmv + oran * kkdf) / 100;
        double carpan = Math.Pow(1 + brutFaiz, vade);   // (1 + brutFaiz)^Vade

        return carpan * brutFaiz / (carpan - 1) * tutar;
    }

    // Metni sayıya çevirir. Kullanıcı "1,39" de yazabilir "1.39" da; ikisi de kabul edilir.
    // Sayı değilse (boş, harf vb.) false döner.
    private static bool SayiyaCevir(string? metin, out double sayi)
    {
        string duzeltilmis = (metin ?? "").Trim().Replace(',', '.');

        bool basarili = double.TryParse(duzeltilmis, NumberStyles.Float, CultureInfo.InvariantCulture, out sayi);

        // "NaN" veya "Infinity" gibi yazılar da sayı sayılır; onları da reddet
        return basarili && double.IsFinite(sayi);
    }

    // 1098.034 -> "1.098,03 TL"
    private string ParaBicimi(double deger)
    {
        return deger.ToString("N2", turkce) + " TL";
    }
}
