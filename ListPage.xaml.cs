namespace GalmatiNicolaeMariusLab7;
using GalmatiNicolaeMariusLab7.Models;
using System;
using Microsoft.Maui.Controls;

public partial class ListPage : ContentPage
{
	public ListPage()
	{
		InitializeComponent();
	}

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;

        Shop selectedShop = ShopPicker.SelectedItem as Shop;
        if (selectedShop is null)
        {
            await DisplayAlert("Error", "Please select a shop", "OK");
            return;
        }

        slist.ShopID = selectedShop.ID;

        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var items = await App.Database.GetShopsAsync();
        ShopPicker.ItemsSource = (System.Collections.IList)items;
        ShopPicker.ItemDisplayBinding = new Binding("ShopDetails");

        var shopl = (ShopList)BindingContext;

        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }

    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((ShopList)this.BindingContext)
        {
            BindingContext = new Product()
        });
    }

    async void OnDeleteItemButtonClicked(object sender, EventArgs e)
    {
        if (listView.SelectedItem is not Product selectedProduct)
        {
            await DisplayAlert("Error", "Please select an item to delete", "OK");
            return;
        }

        bool confirm = await DisplayAlert("Confirm Delete", $"Delete '{selectedProduct.Description}' from the shopping list?", "Yes", "No");
        if (!confirm)
            return;

        var shopList = (ShopList)BindingContext;
        
        // Get and delete the ListProduct entry that links the product to the shopping list
        var listProduct = await App.Database.GetListProductAsync(shopList.ID, selectedProduct.ID);
        
        if (listProduct is not null)
        {
            await App.Database.DeleteListProductAsync(listProduct);
            
            // Refresh the list
            listView.ItemsSource = await App.Database.GetListProductsAsync(shopList.ID);
        }
        else
        {
            await DisplayAlert("Error", "Could not find the product in the shopping list", "OK");
        }
    }
}