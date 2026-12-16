using helpdesk_apps_backend.Helpers;
using helpdesk_apps_backend.Repositories.Implementations;
using helpdesk_apps_backend.Repositories.Interfaces;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace helpdesk_apps_backend
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var configuration = builder.Configuration;
            var corsOrigins = GetRequiredCorsOrigins(configuration);
            var dbConfig = GetDatabaseConfig(configuration);

            // ===== 1. Helper (Singleton: satu objek untuk seluruh aplikasi) =====
            builder.Services.AddSingleton(dbConfig);
            builder.Services.AddSingleton<IDatabaseHelper, DatabaseHelper>();
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // ===== 2. Repository (Scoped: satu objek per request) =====
            builder.Services.AddScoped<IKategoriRepository, KategoriRepository>();
            builder.Services.AddScoped<ITeknisiRepository, TeknisiRepository>();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowSpecificOrigin", builderCors =>
                {
                    builderCors.WithOrigins(corsOrigins)
                               .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE", "OPTIONS")
                               .WithHeaders("Authorization", "Content-Type", "Accept");
                });
            });

            ConfigureInvalidModelState(builder.Services);

            var app = builder.Build();
            ConfigureMiddlewarePipeline(app);
            app.Run();
        }

        private static string[] GetRequiredCorsOrigins(ConfigurationManager configuration)
        {
            var corsOrigins = configuration.GetSection("Key:corsAllowFrom").Get<string[]>();
            if (corsOrigins == null || corsOrigins.Length == 0)
            {
                throw new InvalidOperationException("Konfigurasi CORS 'Key:corsAllowFrom' tidak ditemukan atau kosong.");
            }

            return corsOrigins;
        }

        private static DatabaseConfig GetDatabaseConfig(ConfigurationManager configuration)
        {
            string defaultConnection = configuration["DatabaseSettings:DefaultConnection"] ?? "DefaultConnection";
            var dbConfig = new DatabaseConfig { DefaultConnection = defaultConnection };

            foreach (var connItem in configuration.GetSection("ConnectionStrings").GetChildren())
            {
                var schemas = configuration
                    .GetSection($"DatabaseSettings:Connections:{connItem.Key}:Schemas")
                    .Get<string[]>();

                dbConfig.RegisterConnection(connItem.Key, connItem.Value ?? string.Empty, schemas);
            }

            return dbConfig;
        }

        private static void ConfigureInvalidModelState(IServiceCollection services)
        {
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(ms => ms.Value?.Errors.Count > 0)
                        .SelectMany(ms => ms.Value!.Errors.Select(e => e.ErrorMessage))
                        .Distinct()
                        .ToArray();

                    return new BadRequestObjectResult(new
                    {
                        message = "Bentuk payload yang dikirimkan tidak valid.",
                        errors
                    });
                };
            });
        }

        private static void ConfigureMiddlewarePipeline(WebApplication app)
        {
            app.UseExceptionHandler(exceptionApp =>
            {
                exceptionApp.Run(async context =>
                {
                    var feature = context.Features.Get<IExceptionHandlerFeature>();
                    if (feature?.Error != null)
                    {
                        var logger = context.RequestServices
                            .GetRequiredService<ILoggerFactory>()
                            .CreateLogger("GlobalExceptionHandler");
                        logger.LogError(feature.Error, "Unhandled exception pada {Method} {Path}.", context.Request.Method, context.Request.Path);
                    }

                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(new
                    {
                        message = "Terjadi kesalahan internal pada server."
                    });
                });
            });

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors("AllowSpecificOrigin");
            app.UseAuthorization();
            app.MapControllers();
        }
    }
}