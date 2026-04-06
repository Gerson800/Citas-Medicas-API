using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using CitasMedicasAPI.Data;
using CitasMedicasAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWebApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:3000", "http://127.0.0.1:5500")
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials();
        });
});

// 2. Configurar Entity Framework con MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 3. Configurar JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? "CitasMedicasSecretKey2024!SuperSecure@#123";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "CitasMedicasAPI";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "CitasMedicasClient";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

// 4. Configurar Autorización
builder.Services.AddAuthorization();

// 5. Configurar Controladores
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// 6. Configurar Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Citas Médicas API",
        Version = "v1",
        Description = "API para sistema de citas médicas"
    });
});

// 7. Registrar servicios personalizados
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<AuthService>();

var app = builder.Build();

// 8. Configurar pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 9. Usar CORS, Authentication y Authorization
app.UseCors("AllowWebApp");
app.UseAuthentication();
app.UseAuthorization();

// 10. Mapear controladores
app.MapControllers();

// 11. Ruta de bienvenida
app.MapGet("/", () => new
{
    message = "API de Citas Médicas - Conectado correctamente!",
    version = "1.0.0",
    status = "Operacional",
    dotnetVersion = "8.0"
});

app.Run();