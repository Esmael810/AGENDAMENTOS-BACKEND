using System.Text.Json.Serialization;
using AGENDAMENTOS.BACKEND.API.Configuration;
using AGENDAMENTOS.BACKEND.APPLICATION.DependencyInjection;
using AGENDAMENTOS.BACKEND.APPLICATION.Validators.Collaborators;
using AGENDAMENTOS.BACKEND.INFRA.Database.Contexts;
using AGENDAMENTOS.BACKEND.INFRA.DependencyInjection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using AGENDAMENTOS.BACKEND.INFRA.Security;
using Microsoft.AspNetCore.Diagnostics;
using AGENDAMENTOS.BACKEND.API.Middleware;
using AGENDAMENTOS.BACKEND.APPLICATION.Services.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)) // chave secreta
    };
});
builder.Services.AddAuthorization();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API de Agendamentos",
        Version = "v1",
        Description = "API para gestão de Agendamentos e disponibilidades de colaboradores. Protegida por autenticação JWT"

    });
   /* var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Insira o token JWT no formato: **Bearer {seu_token}**",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer"
        }
    };
    c.AddSecurityDefinition("Bearer", securityScheme);
    c.OperationFilter<AuthorizationOperationFilter>();*/

});

builder.Services.AddDbContext<AgendamentoContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("AgendamentoConnection")));



var connectionString = builder.Configuration.GetConnectionString("AgendamentoConnection")!;
builder.Services.AddInfrastructure(connectionString).AddApplication();

builder.Services.AddSingleton<IDataEncryptionService>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var key = configuration["Encryption:Key"];

    if (string.IsNullOrWhiteSpace(key))
    {
        throw new InvalidOperationException("A chave de criptografia (Encryption:Key) não foi configurada no appsettings.json.");

    }
    return new DataEncryptionService(key);
});

// converte os enun
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddValidatorsFromAssemblyContaining<CreateCollaboratorValidator>();
//builder.Services.AddValidatorsFromAssemblyContaining<CreateCollaboratorValidator>();
builder.Services.AddFluentValidationAutoValidation();

 builder.Services.AddCors(options =>
 {
    options.AddPolicy("FrontendPolicy", policy =>
   {
        policy
           .WithOrigins("http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddControllers();

var app = builder.Build();

app.UseCors("FrontendPolicy");


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API V1");
        c.RoutePrefix = "";
    });
}

app.UseMiddleware<ErrorHandlerMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

