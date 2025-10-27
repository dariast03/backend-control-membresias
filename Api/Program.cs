using System.Reflection;
using Aplicacion.Mapping;
using Aplicacion.UseCases.Dashboard;
using Aplicacion.UseCases.Membresias;
using Aplicacion.UseCases.Notificaciones; // para ubicar ensamblado de UseCases
using Aplicacion.UseCases.Pagos;
using Aplicacion.UseCases.Planes;
using Aplicacion.UseCases.Socios;
using Aplicacion.UseCases.Usuarios;
using AutoMapper;
using Dominio.Interfaces;
using Infraestructura.Data;
using Infraestructura.Repository;
using Infraestructura.Servicios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;


var builder = WebApplication.CreateBuilder(args);

// ================================================================
// 🔹 1. BASE DE DATOS
// ================================================================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("Infraestructura") // importante para migraciones
    )
);

// ================================================================
// 🔹 2. REPOSITORIOS Y SERVICIOS (inyección de dependencias)
// ================================================================
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IFileStorageService, FileStorageService>();
builder.Services.AddScoped<IReportingService, ReportingService>();

// Ejemplo de repositorios específicos (si existen):
builder.Services.AddScoped<IUserRepositorio, UserRepository>();
builder.Services.AddScoped<ISocioRepository, SocioRepository>();
builder.Services.AddScoped<IMembresiaRepository, MembresiaRepository>();
builder.Services.AddScoped<IPagosRepository, PagosRepository>();
builder.Services.AddScoped<IRoleRepository, RolRepository>();
builder.Services.AddScoped<IMembresiaPlanRepository, MembresiaPlanRepository>();
builder.Services.AddScoped<INotificacionesRepository, NotificacionesRepository>();

// ================================================================
// 🔹 3. AUTOMAPPER (mappings separados)
// ================================================================
// Registrar todos los perfiles dentro de la capa Aplicacion
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(typeof(MembresiaProfile).Assembly);
});


// También puedes usar esta opción si tus mappings están en varios archivos:
// builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// ================================================================
// 🔹 4. REGISTRO MANUAL DE USE CASES
// ================================================================
builder.Services.AddScoped<RegistrarUsuarioUseCase>();
builder.Services.AddScoped<LoginUsuarioUseCase>();
builder.Services.AddScoped<ActualizarPerfilUseCase>();
builder.Services.AddScoped<RegistrarSocioUseCase>();
builder.Services.AddScoped<ActualizarSocioUseCase>();
builder.Services.AddScoped<EliminarSocioUseCase>();
builder.Services.AddScoped<ListarSociosUseCase>();
builder.Services.AddScoped<ObtenerSocioPorIdUseCase>();
builder.Services.AddScoped<CambiarEstadoSocioUseCase>();
builder.Services.AddScoped<SolicitarMembresiaUseCase>();
builder.Services.AddScoped<ListarMembresiasUseCase>();
builder.Services.AddScoped<RenovarMembresiaUseCase>();
builder.Services.AddScoped<ObtenerMembresiaActualUseCase>();
builder.Services.AddScoped<RegistrarPagoUseCase>();
builder.Services.AddScoped<ListarPagosUseCase>();
builder.Services.AddScoped<VerHistorialPagosUseCase>();
builder.Services.AddScoped<ConfirmarPagoUseCase>();
builder.Services.AddScoped<ListarNotificacionesUseCase>();
builder.Services.AddScoped<MarcarLeidaUseCase>();
builder.Services.AddScoped<ObtenerEstadisticasAdminUseCase>();
builder.Services.AddScoped<CrearPlanUseCase>();
builder.Services.AddScoped<ActualizarPlanUseCase>();
builder.Services.AddScoped<EliminarPlanUseCase>();
builder.Services.AddScoped<ListarPlanesUseCase>();
builder.Services.AddScoped<ObtenerPlanPorIdUseCase>();
builder.Services.AddScoped<ListarUsuariosUseCase>();

// ================================================================
// 🔹 5. CORS PARA FRONTEND REACT
// ================================================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "https://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// ================================================================
// 🔹 6. CONTROLADORES, JSON Y SWAGGER
// ================================================================
builder.Services.AddControllers()
    .AddJsonOptions(x =>
    {
        x.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        x.JsonSerializerOptions.WriteIndented = true;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API - Sistema de Membresías",
        Version = "v1",
        Description = "Gestión de socios, membresías, pagos y notificaciones."
    });
});

// ================================================================
// 🔹 7. CONSTRUIR APP
// ================================================================
var app = builder.Build();

// ================================================================
// 🔹 8. MIDDLEWARE
// ================================================================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowReactApp");
app.UseAuthorization();
app.MapControllers();
app.Run();
