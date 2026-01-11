using cars;
using System.Windows;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        // Load the stock from the file immediately
        ServiceLocation.Charger();
    }
}