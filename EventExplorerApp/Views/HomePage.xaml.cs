namespace EventExplorerApp.Views;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    private async void OnViewDetailsClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(EventDetailsPage));
    }
}
