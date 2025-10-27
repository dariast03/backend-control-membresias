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
using Dominio.Entities;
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
// 🔹 8. SEEDING DE DATOS (UNA SOLA VEZ)
// ================================================================
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();

    // Asegurar que la base de datos esté creada
    context.Database.EnsureCreated();

    // Verificar si ya hay datos
    if (!context.Usuarios.Any())
    {
        SeedData(context, authService);
    }
}

// ================================================================
// 🔹 9. MIDDLEWARE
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

// ================================================================
// 🔹 MÉTODO DE SEEDING
// ================================================================
void SeedData(AppDbContext context, IAuthService authService)
{
    // Roles
    var adminRole = new Rol { Id = Guid.NewGuid(), Nombre = "Admin" };
    var socioRole = new Rol { Id = Guid.NewGuid(), Nombre = "Socio" };
    context.Roles.AddRange(adminRole, socioRole);

    // Usuarios
    var adminUser = new User
    {
        Id = Guid.NewGuid(),
        Nombres = "Admin",
        Apellidos = "Sistema",
        Email = "admin@example.com",
        PasswordHash = authService.HashPassword("admin123"),
        EsActivo = true,
        FechaRegistro = DateTime.Now
    };
    var socioUser = new User
    {
        Id = Guid.NewGuid(),
        Nombres = "Juan",
        Apellidos = "Perez",
        Email = "socio@example.com",
        PasswordHash = authService.HashPassword("socio123"),
        EsActivo = true,
        FechaRegistro = DateTime.Now
    };
    context.Usuarios.AddRange(adminUser, socioUser);

    // UserRoles
    context.UsuariosRoles.AddRange(
        new UserRole { UserId = adminUser.Id, RoleId = adminRole.Id },
        new UserRole { UserId = socioUser.Id, RoleId = socioRole.Id }
    );

    // Socios
    var socio = new Socio
    {
        Id = Guid.NewGuid(),
        UsuarioId = socioUser.Id,
        CedulaIdentidad = "12345678",
        Profesion = "Ingeniero",
        Direccion = "Calle 123",
        EstadoSocio = "Activo",
        FechaAfiliacion = DateTime.Now
    };
    context.Socios.Add(socio);

    // Planes
    var plan1 = new MembresiaPlan
    {
        Id = Guid.NewGuid(),
        Nombre = "Plan Básico",
        Precio = 50,
        Duracion = 1,
        Descripcion = "Plan mensual básico"
    };
    var plan2 = new MembresiaPlan
    {
        Id = Guid.NewGuid(),
        Nombre = "Plan Premium",
        Precio = 100,
        Duracion = 3,
        Descripcion = "Plan trimestral premium"
    };
    context.Planes.AddRange(plan1, plan2);

    // Membresias
    var membresia = new Membresia
    {
        Id = Guid.NewGuid(),
        UsuarioId = socioUser.Id,
        PlanId = plan1.Id,
        FechaInicio = DateTime.Now,
        FechaFin = DateTime.Now.AddMonths(1),
        FechaSolicitud = DateTime.Now,
        Estado = "Activa",
        Pagado = true,
        NumeroRenovaciones = 0
    };
    context.Membresias.Add(membresia);

    // Pagos
    var pago = new Pagos
    {
        Id = Guid.NewGuid(),
        UsuarioId = socioUser.Id,
        MembresiaId = membresia.Id,
        Monto = plan1.Precio,
        Metodo = "Tarjeta",
        Estado = "Completado",
        Referencia = "Pago inicial",
        FechaPago = DateTime.Now
    };
    context.Pagos.Add(pago);

    // Notificaciones
    var notif = new Notificaciones
    {
        Id = Guid.NewGuid(),
        UsuarioId = socioUser.Id,
        Titulo = "Bienvenido",
        Mensaje = "Tu membresía ha sido activada exitosamente.",
        Tipo = "Informacion",
        Leida = false,
        FechaCreacion = DateTime.Now
    };
    context.Notificaciones.Add(notif);

    // Guardar cambios
    context.SaveChanges();
}
