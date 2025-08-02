using CoreService.API.Extensions;
using CoreService.Application.Common.Interfaces;
using CoreService.CrossCutting.Services;
using CoreService.Infrastructure;
using CoreService.Infrastructure.Services;
using CoreService.Persistence.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 🔧 Services
builder.Services.AddEndpointsApiExplorer();

// Banco de Dados
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("CoreDb")));

builder.Services.AddInfrastructure();

builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
        options.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver();
    });
// Repositórios removidos - User não existe mais

// JWT
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddJwtConfiguration(builder.Configuration);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<AppDbContext>());
builder.Services.AddScoped<IPaginationService, PaginationService>();

//Policies
builder.Services.PoliciesAuth();
builder.Services.AddScoped<IUserContextService, UserContextService>();

// Swagger
#if DEBUG
builder.Services.AddSwaggerConfiguration();
#endif

// Application Layer
builder.Services.AddApplicationServices(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});



var app = builder.Build();

#if DEBUG
app.UseSwagger();
app.UseSwaggerUI();
#endif

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();