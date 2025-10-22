using Microsoft.EntityFrameworkCore;
using SkyTravel.Data;

var builder = WebApplication.CreateBuilder(args);

// =====================================================
// 🔧 Configuración de servicios
// =====================================================

// Agregar soporte para controladores y vistas (MVC)
builder.Services.AddControllersWithViews();

// Conexión a MySQL con Entity Framework Core (Pomelo)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 36)) // Ajusta la versión según tu MySQL
    )
);

var app = builder.Build();

// =====================================================
// ⚙️ Configuración del pipeline de la aplicación
// =====================================================

if (!app.Environment.IsDevelopment())
{
    // Página de error personalizada si no está en desarrollo
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// =====================================================
// 🚀 Configuración de rutas MVC
// =====================================================

// Ruta por defecto: abre el controlador FlightsMvc y la acción Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=FlightsMvc}/{action=Index}/{id?}"
);

app.Run();