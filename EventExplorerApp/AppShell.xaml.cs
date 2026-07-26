using EventExplorerApp.Views;

namespace EventExplorerApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            nameof(EventDetailsPage),
            typeof(EventDetailsPage));
    }
}
