namespace EventExplorerApp.Views;

public partial class EventsPage : ContentPage
{
    public EventsPage()
    {
        InitializeComponent();
    }

    private async void OnViewDetailsClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(EventDetailsPage));
    }
}
