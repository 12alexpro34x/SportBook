using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SportBook.Api.Filters;
using SportBook.Core.Entities;
using SportBook.Core.Interfaces;
using SportBook.Infrastructure.Data;
using SportBook.Infrastructure.Mappings;
using SportBook.Infrastructure.Repositories;
using SportBook.Services.Interfaces;
using SportBook.Services.Services;
using SportBook.Services.Validators;
using System.Security.Claims;
using System.Text;

namespace SportBook.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Configurar la BD MySql

            var connectionString =
                builder.Configuration.GetConnectionString("ConnectionMySql");

            builder.Services.AddDbContext<SportBookDbContext>(options =>
                options.UseMySql(
                    connectionString,
                    ServerVersion.AutoDetect(connectionString)));

            #endregion

            // Registrar Repositorio Generico
            builder.Services.AddScoped(
                typeof(IBaseRepository<>),
                typeof(BaseRepository<>));

            // Registrar Unit of Work
            builder.Services.AddTransient<IUnitOfWork, UnitOfWork>();

            // Registrar Dapper
            builder.Services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();

            builder.Services.AddScoped<IDapperContext, DapperContext>();

            // Registrar Services
            builder.Services.AddTransient<ICanchaService, CanchaService>();

            builder.Services.AddTransient<IReservaService, ReservaService>();

            builder.Services.AddTransient<IUsuarioService, UsuarioService>();

            builder.Services.AddTransient<ISecurityService, SecurityService>();

            builder.Services.AddTransient<IReportesService, ReportesService>();

            // Registrar PasswordHasher
            builder.Services.AddScoped<
                IPasswordHasher<Usuario>,
                PasswordHasher<Usuario>>();

            // Add services to the container.
            builder.Services.AddControllers()
                .ConfigureApiBehaviorOptions(options =>
                {
                    options.SuppressModelStateInvalidFilter = true;
                });

            // Configurar OpenAPI
            builder.Services.AddOpenApi();

            // Registrar AutoMapper
            builder.Services.AddAutoMapper(typeof(CanchaProfile).Assembly);

            // Registrar Validadores de FluentValidation
            builder.Services.AddScoped<CrearReservaDtoValidator>();
            builder.Services.AddScoped<RegistrarUsuarioDtoValidator>();
            builder.Services.AddScoped<LoginDtoValidator>();
            builder.Services.AddScoped<CanchaDtoValidator>();
            builder.Services.AddScoped<CrearUsuarioAdminDtoValidator>();
            builder.Services.AddScoped<ActualizarUsuarioDtoValidator>();
            builder.Services.AddScoped<CambiarRolUsuarioDtoValidator>();
            builder.Services.AddScoped<ActualizarEstadoReservaDtoValidator>();

            // Configurar JWT
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;

            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer =
                            builder.Configuration["Authentication:Issuer"],

                        ValidAudience =
                            builder.Configuration["Authentication:Audience"],

                        IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(
                                    builder.Configuration["Authentication:SecretKey"]
                                    ?? string.Empty)),

                        RoleClaimType = ClaimTypes.Role,
                        NameClaimType = ClaimTypes.Name
                    };
            });

            builder.Services.AddAuthorization();

            var app = builder.Build();

            app.UseMiddleware<ExceptionHandlingMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
