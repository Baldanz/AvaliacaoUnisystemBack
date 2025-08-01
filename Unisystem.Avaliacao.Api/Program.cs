using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Unisystem.Avaliacao.Api;
using Unisystem.Avaliacao.Api.Exxtentions;
using Unisystem.Avaliacao.Application;
using Unisystem.Avaliacao.Common.Security;
using Unisystem.Avaliacao.InversionOfControl;
using Unisystem.Avaliacao.PostgreSql;
using Unisystem.Avaliacao.Services.Ldap;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(s =>
{
    s.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme (Example: 'Bearer 12345abcdef')",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    s.AddSecurityRequirement(new OpenApiSecurityRequirement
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


builder.Services.AddDbContext<PostgreSqlContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("UnisystemPostgresqlConn"),
        b => b.MigrationsAssembly("Unisystem.Avaliacao.PostgreSql")
    )
);

builder.Services.Configure<LdapSettings>(
    builder.Configuration.GetSection("UnisystemLDAP"));

builder.Services.AddJwtAuthentication(builder.Configuration);
builder.RegisterDependencies();

builder.Services.AddAutoMapper(typeof(Program).Assembly, typeof(ApplicationLayer).Assembly);

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblies(
        typeof(ApplicationLayer).Assembly,
        typeof(Program).Assembly
    );
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

var app = builder.Build();

app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.ApplyMigrations();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();