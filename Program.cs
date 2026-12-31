
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GestionFacultadesCarrerasIdentity.Models;
using ApplicationUser = GestionFacultadesCarrerasIdentity.Data.ApplicationUser;

var builder = WebApplication.CreateBuilder(args);

// Configurar conexión con SQL Server (.\SQLEXPRESS / GestionFacultadesCarrerasIdentityDb)
var connectionString = builder.Configuration.GetConnectionString(
    "GestionFacultadesCarrerasIdentityContext")
    ?? throw new InvalidOperationException("Connection string not found.");

// Registrar el contexto de base de datos
builder.Services.AddDbContext<GestionFacultadesCarrerasIdentityContext>(
    options => options.UseSqlServer(connectionString));

// Configurar ASP.NET Core Identity y roles
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.SignIn.RequireConfirmedEmail = false;

    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 6;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<GestionFacultadesCarrerasIdentityContext>();

// Configurar caché en memoria y Session para la transacción del proyecto
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Servicios MVC y páginas Razor de Identity
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// Crear roles y usuarios de prueba automáticamente (con warning si falta User Secret)
using (var scope = app.Services.CreateScope())
{
    var servicios = scope.ServiceProvider;
    var logger = servicios.GetRequiredService<ILogger<Program>>();
    var userManager = servicios.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = servicios.GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles = { "Coordinador", "Aspirante" };
    foreach (var rol in roles)
    {
        if (!await roleManager.RoleExistsAsync(rol))
        {
            var resultado = await roleManager.CreateAsync(new IdentityRole(rol));
            if (!resultado.Succeeded)
                throw new Exception(string.Join("; ", resultado.Errors.Select(e => e.Description)));
        }
    }

    var usuariosPrueba = new[]
    {
        new { Email = "coordinador@example.com", Rol = "Coordinador" },
        new { Email = "aspirante@example.com", Rol = "Aspirante" }
    };

    var clavePrueba = builder.Configuration["SeedUsers:Password"];

    if (string.IsNullOrWhiteSpace(clavePrueba))
    {
        logger.LogWarning(
            "No se encontró 'SeedUsers:Password' en User Secrets. " +
            "Se omitió la creación automática de usuarios de prueba, pero la aplicación continuará normalmente.");
    }
    else
    {
        foreach (var datos in usuariosPrueba)
        {
            var usuario = await userManager.FindByEmailAsync(datos.Email);

            if (usuario == null)
            {
                usuario = new ApplicationUser
                {
                    UserName = datos.Email,
                    Email = datos.Email,
                    EmailConfirmed = true
                };

                var resultado = await userManager.CreateAsync(usuario, clavePrueba);
                if (!resultado.Succeeded)
                    throw new Exception(string.Join("; ", resultado.Errors.Select(e => e.Description)));
            }

            if (!await userManager.IsInRoleAsync(usuario, datos.Rol))
            {
                var resultado = await userManager.AddToRoleAsync(usuario, datos.Rol);
                if (!resultado.Succeeded)
                    throw new Exception(string.Join("; ", resultado.Errors.Select(e => e.Description)));
            }
        }
    }
}

// Configurar manejo de errores
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Middleware HTTP (orden clave: Routing -> Auth -> Session -> Endpoints)
app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

app.Run();
