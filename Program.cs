using T2CAMPOSCRUZJHOSEPANTONY.Data;
using T2CAMPOSCRUZJHOSEPANTONY.Repositories;
using T2CAMPOSCRUZJHOSEPANTONY.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<ConexionBD>();
//Agregamos cada interfaz que se crea en el proyecto
builder.Services.AddScoped<IPasajeRepository, PasajeRepository>();
builder.Services.AddScoped<IPasajeService, PasajeService>();
builder.Services.AddHttpClient();

builder.Services.AddHttpClient("api", client =>
{
    client.BaseAddress = new Uri("https://localhost:7242/");
});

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
    pattern: "{controller=Pasajes}/{action=ListadoPasajes}/{id?}")
    .WithStaticAssets();


app.Run();
