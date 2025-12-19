using Android.App;
using Android.Content.PM;
using Android.OS;

namespace TaxiParkMobile;

[Activity(
    Label = "Taxi Park",  
    Theme = "@style/Theme.MaterialComponents.DayNight.NoActionBar", 
    MainLauncher = true, 
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
}