using GymApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<GymContext>(opciones =>
    opciones.UseSqlite(builder.Configuration.GetConnectionString("Gimnasio")));

builder.Services.AddCors(opciones => opciones.AddPolicy("Frontend", politica =>
    politica.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<GymContext>().Database.EnsureCreated();
}

var rutaFrontend = Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, "..", "..", "Frontend"));
if (Directory.Exists(rutaFrontend))
{
    var archivos = new PhysicalFileProvider(rutaFrontend);
    app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = archivos });
    app.UseStaticFiles(new StaticFileOptions { FileProvider = archivos });
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("Frontend");
app.MapControllers();
app.Run();
