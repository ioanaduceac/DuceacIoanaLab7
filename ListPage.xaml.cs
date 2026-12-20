
using DuceacIoanaLab7.Data;
using DuceacIoanaLab7.Models;

namespace DuceacIoanaLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    readonly IShopListService service;

    public ListPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service; 
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value) && value is ShopList slist)
            BindingContext = slist;
        else
            BindingContext = new ShopList();
    }

    async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlertAsync("Date incomplete",
                "Introduceți descrierea listei de cumpărături.", "OK");
            return;
        }

        if (slist.Budget <= 0)
        {
            await DisplayAlertAsync("Buget invalid",
                "Bugetul trebuie să fie un număr pozitiv.", "OK");
            return;
        }

        slist.Date = DateTime.Now;
        try
        {
            await service.SaveShopListAsync(slist);
            await Shell.Current.GoToAsync("..");
        }
        catch (InvalidOperationException ex)
        {
            await DisplayAlertAsync("Eroare", ex.Message, "OK");
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync("Eroare",
                $"Lista nu a putut fi salvată: {ex.Message}", "OK");
        }
    }

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (slist.ID != 0)
        {
            bool confirm = await DisplayAlertAsync("Confirmare",
                $"Ștergeți lista „{slist.Description}”?", "Da", "Nu");
            if (!confirm)
                return;
            try
            {
                await service.DeleteShopListAsync(slist);
            }
            catch (HttpRequestException ex)
            {
                await DisplayAlertAsync("Eroare",
                    $"Lista nu a putut fi ștearsă: {ex.Message}", "OK");
                return;
            }
        }

        
        await Shell.Current.GoToAsync("..");
    }
}