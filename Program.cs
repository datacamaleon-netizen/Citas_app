using CitasApp.Core.Ports.In;
using CitasApp.Core.Ports.Out;
using CitasApp.Core.UseCases;
using CitasApp.Infrastructure.Adapters.Out;

var builder = WebApplication.CreateBuilder(args);

// Servicios
builder.Services.AddRazorPages();

// Inyección de dependencias
builder.Services.AddScoped<ICitaRepository, JsonCitaRepository>();
builder.Services.AddScoped<IGestionarCitaUseCase, GestionarCitaInteractor>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();
app.MapRazorPages();

app.Run();