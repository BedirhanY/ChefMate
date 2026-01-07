namespace ChefMate;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        // Detay sayfasına geçiş için gerekli
        Routing.RegisterRoute("DetailPage", typeof(ChefMate.Views.DetailPage));
    }
}