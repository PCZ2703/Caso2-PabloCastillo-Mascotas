using MascotasCostaRica.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// La aplicacion MVC solo maneja la parte visual: toda la informacion se pide a la API REST
builder.Services.AddHttpClient<IVeterinariaApi, VeterinariaApi>(cliente =>
{
    var urlApi = builder.Configuration["ApiUrl"] ?? throw new InvalidOperationException("Falta la configuracion ApiUrl.");
    cliente.BaseAddress = new Uri(urlApi);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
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
