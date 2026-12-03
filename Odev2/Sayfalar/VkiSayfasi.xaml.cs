namespace Odev2.Sayfalar;

public partial class VkiSayfasi : ContentPage
{
    public VkiSayfasi()
    {
        InitializeComponent();

        // Sayfa açılır açılmaz başlangıç değerleriyle (70 kg, 170 cm) hesapla
        VkiyiGuncelle();
    }

    // İki slider da bu olaya bağlı: hangisi değişirse değişsin VKİ anında yeniden hesaplanır
    private void OlcuDegisti(object? sender, ValueChangedEventArgs e)
    {
        VkiyiGuncelle();
    }

    private void VkiyiGuncelle()
    {
        // Slider ondalıklı değer verir; tam sayıya yuvarlayıp hem etikette hem hesapta aynısını kullan
        int kilo = (int)Math.Round(sldKilo.Value);
        int boyCm = (int)Math.Round(sldBoy.Value);

        lblKilo.Text = $"{kilo} kg";
        lblBoy.Text = $"{boyCm} cm";

        // Boy 0 olursa sıfıra bölme olur. Slider en az 100 cm verdiği için buraya düşmez,
        // yine de koruma olarak kontrol ediliyor.
        if (boyCm <= 0)
        {
            lblVki.Text = "-";
            lblDurum.Text = "Boy 0 olamaz";
            return;
        }

        // 100.0 yazıldı: 170 / 100 tam sayı bölmesi olup 1 vermesin, 1.7 versin
        double boyMetre = boyCm / 100.0;
        double vki = kilo / (boyMetre * boyMetre);

        lblVki.Text = vki.ToString("F2");   // virgülden sonra 2 basamak: 24,22
        lblDurum.Text = VkiDurumu(vki);
    }

    // VKİ değerine göre durum (sınırlar ödevde verilen tablodan)
    private static string VkiDurumu(double vki)
    {
        if (vki < 16)
            return "İleri düzeyde zayıf";
        if (vki < 17)
            return "Orta düzeyde zayıf";
        if (vki < 18.5)
            return "Hafif düzeyde zayıf";
        if (vki < 25)
            return "Normal kilolu";
        if (vki < 30)
            return "Hafif şişman / Fazla kilolu";
        if (vki < 35)
            return "1. derecede obez";
        if (vki < 40)
            return "2. derecede obez";

        return "3. derecede obez / Morbid obez";
    }
}
