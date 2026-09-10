using System.Collections.ObjectModel;

namespace MauiCollectionViewSelectionRepro;

public partial class MainPage : ContentPage
{
    private readonly ObservableCollection<Item> _items =
    [
        new("Alpha", "First item"),
        new("Beta", "Second item"),
        new("Gamma", "Third item"),
        new("Delta", "Fourth item"),
        new("Epsilon", "Fifth item"),
        new("Zeta", "Sixth item"),
        new("Eta", "Seventh item"),
        new("Theta", "Eighth item")
    ];

    public MainPage()
    {
        InitializeComponent();
        ItemsView.ItemsSource = _items;
    }

    private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var current = e.CurrentSelection.FirstOrDefault() as Item;
        SelectionLabel.Text = current is null
            ? "Selected: none"
            : $"Selected: {current.Title}";
    }

    private sealed record Item(string Title, string Description);
}
