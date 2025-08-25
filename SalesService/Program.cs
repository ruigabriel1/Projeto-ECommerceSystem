using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SalesService.Infrastructure;
using SalesService.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Adicionar serviços ao container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configurar Swagger
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "API do Serviço de Vendas", Version = "v1" });
    
    // Adicionar autenticação JWT Bearer ao Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Cabeçalho de autorização JWT usando o esquema Bearer",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Configurar Entity Framework com SQL Server
var salesConnectionString = builder.Configuration.GetConnectionString("SalesDatabase");
if (string.IsNullOrEmpty(salesConnectionString))
{
    throw new InvalidOperationException("Connection string 'SalesDatabase' not found.");
}
builder.Services.AddDbContext<SalesDbContext>(options =>
    options.UseSqlServer(salesConnectionString));

// Configurar HttpClient para comunicação com InventoryService
builder.Services.AddHttpClient("InventoryService", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["InventoryService:BaseUrl"] ?? "http://localhost:5001");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// Configurar Publicador RabbitMQ
builder.Services.AddSingleton<IRabbitMQPublisher, RabbitMQPublisher>(provider =>
{
    var logger = provider.GetRequiredService<ILogger<RabbitMQPublisher>>();
    var configuration = provider.GetRequiredService<IConfiguration>();
    
    return new RabbitMQPublisher(
        logger,
        configuration["RabbitMQ:HostName"] ?? "localhost",
        configuration["RabbitMQ:UserName"] ?? "guest",
        configuration["RabbitMQ:Password"] ?? "guest",
        configuration["RabbitMQ:ExchangeName"] ?? "ecommerce_exchange",
        configuration["RabbitMQ:RoutingKey"] ?? "sale.confirmed");
});

// Registrar serviços
builder.Services.AddScoped<OrderService>();

// Configurar Autenticação JWT
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var key = Encoding.ASCII.GetBytes(jwtSettings["SecretKey"] ?? "default_secret_key_here_change_in_production");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configurar o pipeline de requisições HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Aplicar migrações e popular o banco de dados
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<SalesDbContext>();
    SalesDbInitializer.Initialize(dbContext);
}

app.Run();
