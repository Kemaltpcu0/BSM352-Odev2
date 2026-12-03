namespace Odev2;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Renkler açık tema için seçildi; Windows koyu temada olsa da uygulama açık görünsün
        UserAppTheme = AppTheme.Light;
    }

      
    protected override Window CreateWindow(IActivationState? activationState)
    {
        // açıldığındaki ilk sayfa
        return new Window(new AppShell());
    }
}
