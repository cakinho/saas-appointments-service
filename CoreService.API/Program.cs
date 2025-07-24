using CoreService.API.Extensions;
using CoreService.Application.Common.Interfaces;
using CoreService.Application.Interfaces.Commission;
using CoreService.Application.Interfaces.Pedido;
using CoreService.Application.Queries.Commission.Services;
using CoreService.Application.Queries.Orders.Services;
using CoreService.Application.Services;
using CoreService.CrossCutting.Services;
using CoreService.Domain.Interfaces;
using CoreService.Domain.Interfaces.Queries.Commission;
using CoreService.Domain.Interfaces.Queries.Pedidos;
using CoreService.Infrastructure;
using CoreService.Infrastructure.Repositories;
using CoreService.Infrastructure.Repositories.Commission;
using CoreService.Infrastructure.Repositories.Pedidos;
using CoreService.Infrastructure.Repositories.Usuario;
using CoreService.Infrastructure.Services;
using CoreService.Persistence.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 🔧 Services
builder.Services.AddEndpointsApiExplorer();

// Banco de Dados
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CoreDb")));


builder.Services.AddInfrastructure();

builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
    });
builder.Services.AddEndpointsApiExplorer();
// Repositórios
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<ICommissionRepository, CommissionRepository>();

// JWT
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddJwtConfiguration(builder.Configuration);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserAccessor, UserAccessor>();
builder.Services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<AppDbContext>());
builder.Services.AddScoped<IPaginationService, PaginationService>();

//Policies
builder.Services.PoliciesAuth();
builder.Services.AddScoped<IUserContextService, UserContextService>();
builder.Services.AddScoped<ICommissionService, CommissionService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<ICommissionQueryService, CommissionQueryService>();

builder.Services.AddScoped<ICommissionQueryService, CommissionQueryService>();
builder.Services.AddScoped<ICommissionRepository, CommissionRepository>();
builder.Services.AddScoped<ICommissionQueryRepository, CommissionQueryRepository>();
builder.Services.AddScoped<IOrderQueryRepository, OrderQueryRepository>();
builder.Services.AddScoped<ICatalogRepository, CatalogRepository>();
builder.Services.AddScoped<IOrderQueryService, OrderQueryService>();
//builder.Services.AddScoped<IClienteRepository, ClienteRepository>();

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