using Microsoft.EntityFrameworkCore;
using WebBibliotecaREV.Data;                // DbContext
using WebBibliotecaREV.Mapper;              // AutoMapper Profile
using WebBibliotecaREV.Repositories;        // Repositorios
using WebBibliotecaREV.Repositories.Interfaces;
using WebBibliotecaREV.Services;            // Servicios
using WebBibliotecaREV.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// 👉 Configuración del DbContext con SQL Server
builder.Services.AddDbContext<AppDbContextREV>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 👉 Configuración de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

// 👉 Registro de Repositorios
builder.Services.AddScoped<IUsuarioRepositoryREV, UsuarioRepositoryREV>();
builder.Services.AddScoped<ILibroRepositoryREV, LibroRepositoryREV>();
builder.Services.AddScoped<IPrestamoRepositoryREV, PrestamoRepositoryREV>();

// 👉 Registro de Servicios
builder.Services.AddScoped<IUsuarioServiceREV, UsuarioServiceREV>();
builder.Services.AddScoped<ILibroServiceREV, LibroServiceREV>();
builder.Services.AddScoped<IPrestamoServiceREV, PrestamoServiceREV>();

// 👉 AutoMapper
builder.Services.AddAutoMapper(typeof(AutoMapperProfileREV));

// 👉 Controllers y Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 👉 Construcción de la aplicación (SOLO UNA VEZ)
var app = builder.Build();

// 👉 Configuración del pipeline HTTP
app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
