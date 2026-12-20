using DuceacIoanaLab7.Data;
using DuceacIoanaLab7.Models;

namespace DuceacIoanaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;

    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadShopListsAsync(searchBar?.Text);
    }

    async Task LoadShopListsAsync(string? searchText = null)
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync("Fără conexiune",
                "Verificați conexiunea la internet.", "OK");
            return;
        }

        try
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                collectionView.ItemsSource = await service.GetShopListsAsync();
            }
            else
            {
                collectionView.ItemsSource = await service.SearchShopListsAsync(searchText);
            }
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync("Eroare",
                $"Listele nu au putut fi încărcate: {ex.Message}", "OK");
        }
    }

    async void OnRefreshing(object? sender, EventArgs e)
    {
        await LoadShopListsAsync(searchBar.Text);
        refreshView.IsRefreshing = false;
    }

    async void OnSearchButtonPressed(object? sender, EventArgs e)
    {
        await LoadShopListsAsync(searchBar.Text);
    }

    async void OnSearchBarTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(e.NewTextValue))
        {
            await LoadShopListsAsync();
        }
    }

    async void OnShopListAddedClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = new ShopList()
        });
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = slist
        });
    }
}