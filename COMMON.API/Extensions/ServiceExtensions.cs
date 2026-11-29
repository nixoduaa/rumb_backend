using COMMON.API.HostedServices;
using COMMON.API.Swagger;
using Contracts;
using Contracts.MujeresBuscadoras;
using LoggerService;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Oracle.EntityFrameworkCore.Infrastructure;
using Repository;
using Repository.MujeresBuscadoras;
using Service;
using Service.Contracts;
using System.Reflection;
using System.Text;

namespace COMMON.API.Extensions
{
    public static class ServiceExtensions
    {
        /// <summary>
        /// Variable de entorno con la clave de firma de los JWT. Es la misma que usa TRANSVERSAL.API
        /// para emitir los tokens (api/auth/login), por eso conserva el nombre del RUV.
        /// </summary>
        private const string VariableClaveJwt = "NUEVO_RUV";

        public static void ConfigureCors(this IServiceCollection services) =>
           services.AddCors(options =>
           {
               options.AddPolicy("CorsPolicy", builder =>
                   builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader());
           });

        public static void ConfigureIISIntegration(this IServiceCollection services) =>
            services.Configure<IISOptions>(options =>
            {
            });

        public static void ConfigureLoggerService(this IServiceCollection services) =>
            services.AddSingleton<ILoggerManager, LoggerManager>();

        public static void ConfigureRepositoryManager(this IServiceCollection services)
        {
            services.AddScoped<IFileRepository, FileRepository>();
            services.AddScoped<IRepositoryMujeresBuscadorasManager, RepositoryMujeresBuscadorasManager>();
        }

        public static void ConfigureServiceManager(this IServiceCollection services) =>
            services.AddScoped<IServiceMujeresBuscadorasManager, ServiceMujeresBuscadorasManager>();

        /// <summary>
        /// Proceso en segundo plano que elimina los borradores vencidos.
        /// </summary>
        public static void ConfigureLimpiezaBorradores(this IServiceCollection services) =>
            services.AddHostedService<LimpiezaBorradoresHostedService>();

        /// <remarks>
        /// ruvdes es Oracle 19c. Oracle.EntityFrameworkCore 8.23 genera SQL de Oracle 23 por defecto (literales TRUE/FALSE)
        /// y en 19c esas consultas fallan con ORA-00904 "FALSE".
        /// </remarks>
        public static void ConfigureSqlContext(this IServiceCollection services, IConfiguration configuration) =>
            services.AddDbContext<RepositoryMujeresBuscadorasContext>(opts =>
                opts.UseOracle(configuration.GetConnectionString("MujeresBuscadorasConnection"),
                    oracle => oracle.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19)));

        public static void ConfigureJWT(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection("JwtSettings");
            var secretKey = Environment.GetEnvironmentVariable(VariableClaveJwt);

            if (string.IsNullOrWhiteSpace(secretKey))
                throw new InvalidOperationException(
                    $"No se encontró la variable de entorno '{VariableClaveJwt}' con la clave de firma JWT (debe ser la misma de TRANSVERSAL.API).");

            services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = jwtSettings["validIssuer"],
                    ValidAudience = jwtSettings["validAudience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                };
            });
        }

        public static void ConfigureSwagger(this IServiceCollection services, string title)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = title,
                    Version = "v1"
                });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Encabezado de autorización JWT usando el esquema Bearer. \r\n\r\n Ingresa 'Bearer' [espacio] y luego tu token en el campo de texto a continuación.\r\n\r\nEjemplo: \"Bearer sdf24si/&sd\"",
                });
                c.SchemaFilter<OrderPropertiesSchemaFilter>();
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
                        new string[] { }
                    }
                });

                // Comentarios XML del proyecto <API>.Presentation (GenerateDocumentationFile).
                var xmlFile = $"{Assembly.GetEntryAssembly()?.GetName().Name}.Presentation.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                    c.IncludeXmlComments(xmlPath);
            });
        }

        public static WebApplication UseCommonSwagger(this WebApplication app, string title)
        {
            app.UseSwagger();

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("v1/swagger.json", $"{title} v1");
            });

            return app;
        }
    }
}
