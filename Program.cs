// Landing estática de lesteller.com.
// Es un proyecto ASP.NET Core mínimo solo para que el despliegue desde GitHub de SmarterASP
// lo reconozca (necesita un .csproj). Sirve wwwroot/index.html y nada más.
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseHttpsRedirection();
app.UseDefaultFiles();   // "/" -> index.html
app.UseStaticFiles();    // archivos de wwwroot

// Cualquier ruta desconocida vuelve a la página principal.
app.MapFallbackToFile("index.html");

app.Run();
