using EventosAPI.Datos;
using EventosAPI.Entidades;
using EventosAPI.Interfaces;
using EventosAPI.Middlewares;
using EventosAPI.Opciones;
using EventosAPI.Repositorios;
using EventosAPI.Servicios;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Área de servicios

builder.Services.AddTransient<IServicioHash, ServicioHash>();
builder.Services.AddScoped<IServicioUsuario, ServicioUsuario>();
builder.Services.AddScoped<SignInManager<Usuario>>();
builder.Services.AddSingleton<IRepositorioConsultas, RepositorioConsultasEnMemoria>();

builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddDbContext<ApplicationDbContext>(opciones => opciones.UseSqlServer("name=DefaultConnection"));
builder.Services.AddAutoMapper(opciones => opciones.AddMaps(typeof(Program).Assembly));
builder.Services.AddOptions<EventosOpciones>().Bind(builder.Configuration.GetSection(EventosOpciones.Seccion)).ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddDataProtection();
builder.Services.AddHttpContextAccessor();

string[] origenesPermitidos = builder.Configuration.GetSection("OrigenesPermitidos").Get<string[]>() ?? [];

builder.Services.AddCors(opciones => opciones.AddDefaultPolicy(politica => politica.WithOrigins(origenesPermitidos).AllowAnyMethod().AllowAnyHeader().WithExposedHeaders("version-api")));

string llaveJWT = builder.Configuration["LlaveJWT"] ?? throw new InvalidOperationException("Falta LlaveJWT en los secretos de usuario.");

builder.Services.AddIdentityCore<Usuario>().AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();
builder.Services.AddAuthentication().AddJwtBearer(opciones =>
{
    opciones.MapInboundClaims = false;
    opciones.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(llaveJWT)),
        ClockSkew = TimeSpan.Zero
    };
});
builder.Services.AddAuthorizationBuilder().AddPolicy("esadmin", politica => politica.RequireClaim("esadmin"));

var app = builder.Build();

// Área de Middlewares

app.UseTiempoDeRespuesta();
app.UseVersionApi();
app.UseCors();
app.UseMantenimiento();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
