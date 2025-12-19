using TaxiParkMobile.Data;
using TaxiParkMobile.Models;
using Microsoft.EntityFrameworkCore;
using Android.Util;
using TaxiParkMobile.Services;

namespace TaxiParkMobile.Pages;

public partial class ListPage : ContentPage
{
    private TaxiDbContext _context = new TaxiDbContext();
    private readonly IDriverRepository _repository; 
    public ListPage(IDriverRepository repository)
    {
        InitializeComponent();
        _repository = repository;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadData();
    }

    private async Task LoadData()
    {
        try 
        {
            var drivers = await _repository.GetAllAsync();
            DriversCollection.ItemsSource = drivers;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось загрузить данные: {ex.Message}", "OK");
        }
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EditPage(0));
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Driver selectedDriver)
        {
            await Navigation.PushAsync(new EditPage(selectedDriver.Id));
            DriversCollection.SelectedItem = null;
        }
    }

    private async void OnDeleteTapped(object sender, TappedEventArgs e)
    {
        var frame = (Frame)sender;
        var driver = (Driver)frame.BindingContext;
        
        bool answer = await DisplayAlert("Удаление", $"Удалить {driver.FullName}?", "Да", "Нет");
        if (answer)
        {
            try 
            {
                _context.Drivers.Remove(driver);
                await _context.SaveChangesAsync();

                await LoadData();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка БД", ex.Message + "\n" + ex.InnerException?.Message, "OK");
                await DisplayAlert("Ошибка", "Нельзя удалить водителя с поездками (FK Constraint)", "OK");
            }
        }
    }
    private async void OnEditTapped(object sender, TappedEventArgs e)
{
    var frame = (Frame)sender;
    
    var driver = (Driver)frame.BindingContext;

    if (driver != null)
    {
        await Navigation.PushAsync(new EditPage(driver.Id));
    }
}
}