using CA_3.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<CropRecommendationService>();

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<CA_3.Services.ArduinoSensorService>();

builder.Services.AddHostedService(provider =>
    provider.GetRequiredService<
        CA_3.Services.ArduinoSensorService>());
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
