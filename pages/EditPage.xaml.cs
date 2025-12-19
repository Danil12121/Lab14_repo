using TaxiParkMobile.Data;
using TaxiParkMobile.Models;
using Microsoft.Maui.Controls; 

namespace TaxiParkMobile.Pages;

public partial class EditPage : ContentPage
{
    private int _driverId;
    private TaxiDbContext _context = new TaxiDbContext();

    public EditPage(int driverId)
    {
        InitializeComponent();
        _driverId = driverId;
        LoadDriver();
    }

    private async void LoadDriver()
    {
        if (_driverId > 0)
        {
            var driver = await _context.Drivers.FindAsync(_driverId);
            if (driver != null)
            {
                EntryName.Text = driver.FullName;
                EntryPhone.Text = driver.PhoneNumber;
                EntryLicense.Text = driver.LicenseNumber;
                EntrySalary.Text = driver.Salary.ToString();
                PickerDate.Date = driver.HireDate;
                EntryStatus.Text = ((int)driver.Status).ToString();
            }
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EntryName.Text)) 
        {
            await DisplayAlert("Ошибка", "Введите имя", "ОК");
            return;
        }

        decimal.TryParse(EntrySalary.Text, out decimal salary);
        int.TryParse(EntryStatus.Text, out int statusVal);

        if (_driverId == 0)
        {
            var newDriver = new Driver
            {
                FullName = EntryName.Text,
                PhoneNumber = EntryPhone.Text,
                LicenseNumber = EntryLicense.Text,
                HireDate = PickerDate.Date,
                Salary = salary,
                Status = (DriverStatus)statusVal
            };
            _context.Drivers.Add(newDriver);
        }
        else
        {
            var driver = await _context.Drivers.FindAsync(_driverId);
            if (driver != null)
            {
                driver.FullName = EntryName.Text;
                driver.PhoneNumber = EntryPhone.Text;
                driver.LicenseNumber = EntryLicense.Text;
                driver.HireDate = PickerDate.Date;
                driver.Salary = salary;
                driver.Status = (DriverStatus)statusVal;
            }
        }

        await _context.SaveChangesAsync();
        await Navigation.PopAsync(); 
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}