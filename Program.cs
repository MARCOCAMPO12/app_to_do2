using app_to_do.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Registrar AuthService para que pueda ser usado en el controlador
builder.Services.AddScoped<AuthService>();
// Registrar DogWcfClientService para el perrito
builder.Services.AddScoped<DogWcfClientService>();   // ← NUEVA LÍNEA

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Configurar la ruta por defecto para que vaya a Account/Login
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();