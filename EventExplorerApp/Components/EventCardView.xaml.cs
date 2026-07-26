namespace EventExplorerApp.Components;

public partial class EventCardView : ContentView
{
    public static readonly BindableProperty EventIconProperty = BindableProperty.Create(
        nameof(EventIcon),
        typeof(string),
        typeof(EventCardView),
        string.Empty);

    public static readonly BindableProperty IconDescriptionProperty = BindableProperty.Create(
        nameof(IconDescription),
        typeof(string),
        typeof(EventCardView),
        string.Empty);

    public static readonly BindableProperty IconBackgroundColorProperty = BindableProperty.Create(
        nameof(IconBackgroundColor),
        typeof(Color),
        typeof(EventCardView),
        Colors.Transparent);

    public static readonly BindableProperty EventNameProperty = BindableProperty.Create(
        nameof(EventName),
        typeof(string),
        typeof(EventCardView),
        string.Empty);

    public static readonly BindableProperty EventDateProperty = BindableProperty.Create(
        nameof(EventDate),
        typeof(string),
        typeof(EventCardView),
        string.Empty);

    public static readonly BindableProperty LocationProperty = BindableProperty.Create(
        nameof(Location),
        typeof(string),
        typeof(EventCardView),
        string.Empty);

    public static readonly BindableProperty CategoryProperty = BindableProperty.Create(
        nameof(Category),
        typeof(string),
        typeof(EventCardView),
        string.Empty);

    public static readonly BindableProperty DetailsHintProperty = BindableProperty.Create(
        nameof(DetailsHint),
        typeof(string),
        typeof(EventCardView),
        "Opens the event details");

    public EventCardView()
    {
        InitializeComponent();
    }

    public event EventHandler? ViewDetailsClicked;

    public string EventIcon
    {
        get => (string)GetValue(EventIconProperty);
        set => SetValue(EventIconProperty, value);
    }

    public string IconDescription
    {
        get => (string)GetValue(IconDescriptionProperty);
        set => SetValue(IconDescriptionProperty, value);
    }

    public Color IconBackgroundColor
    {
        get => (Color)GetValue(IconBackgroundColorProperty);
        set => SetValue(IconBackgroundColorProperty, value);
    }

    public string EventName
    {
        get => (string)GetValue(EventNameProperty);
        set => SetValue(EventNameProperty, value);
    }

    public string EventDate
    {
        get => (string)GetValue(EventDateProperty);
        set => SetValue(EventDateProperty, value);
    }

    public string Location
    {
        get => (string)GetValue(LocationProperty);
        set => SetValue(LocationProperty, value);
    }

    public string Category
    {
        get => (string)GetValue(CategoryProperty);
        set => SetValue(CategoryProperty, value);
    }

    public string DetailsHint
    {
        get => (string)GetValue(DetailsHintProperty);
        set => SetValue(DetailsHintProperty, value);
    }

    private void OnViewDetailsClicked(object? sender, EventArgs e)
    {
        ViewDetailsClicked?.Invoke(this, EventArgs.Empty);
    }
}
