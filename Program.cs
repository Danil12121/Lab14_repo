using Microsoft.Extensions.Logging;
using Microsoft.Maui.Hosting;    
using Microsoft.Maui.Controls.Hosting; 
using TaxiParkMobile.Models;
using TaxiParkMobile.Data;
using TaxiParkMobile.Services;

namespace TaxiParkMobile;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		      builder.Services.AddDbContext<TaxiDbContext>();


        builder.Services.AddTransient<Pages.ListPage>();
        builder.Services.AddTransient<Pages.EditPage>();


        builder.Services.AddSingleton<IDriverRepository, DriverApiRepository>();

        return builder.Build();
	}
}
