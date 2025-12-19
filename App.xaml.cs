namespace TaxiParkMobile;

public partial class App : Application
{
public App(IServiceProvider services)
{
    InitializeComponent();
    var listPage = services.GetRequiredService<Pages.ListPage>();
    MainPage = new NavigationPage(listPage);
}
}