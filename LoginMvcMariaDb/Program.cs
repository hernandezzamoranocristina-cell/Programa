using LoginMvcMariaDb.Data;
using LoginMvcMariaDb.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();
builder.Services.AddControllers();

builder.Services.AddSingleton<MariaDbConnectionFactory>();

// Inicio de sesión
builder.Services.AddScoped<IAuthService, AuthService>();

// CRUD de materias
builder.Services.AddScoped<IMateriaService, MateriaService>();

// CRUD de usuarios/alumnos
builder.Services.AddScoped<IUsuarioService, UsuarioService>();

builder.Services.AddScoped<ICalificacionService, CalificacionService>();

// ======================================================
// 4. AUTENTICACIÓN CON COOKIES
// ======================================================

builder.Services
    .AddAuthentication(
        CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/Login";

        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();


// ======================================================
// 5. CONSTRUIR LA APLICACIÓN
// ======================================================

var app = builder.Build();


// ======================================================
// 6. MANEJO DE ERRORES
// ======================================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}


// ======================================================
// 7. ARCHIVOS ESTÁTICOS
// ======================================================

app.UseStaticFiles();


// ======================================================
// 8. ENRUTAMIENTO
// ======================================================

app.UseRouting();


// ======================================================
// 9. SEGURIDAD
// ======================================================

app.UseAuthentication();
app.UseAuthorization();


// ======================================================
// 10. RUTAS DE API REST
// ======================================================

app.MapControllers();


// ======================================================
// 11. RUTA MVC
// ======================================================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");


// ======================================================
// 12. EJECUTAR LA APLICACIÓN
// ======================================================

app.Run();