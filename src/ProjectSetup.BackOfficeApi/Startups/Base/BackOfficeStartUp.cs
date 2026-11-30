using Asp.Versioning;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using ProjectSetup.Shared.Modules.Common.Extensions.Filter;
using ProjectSetup.Shared.Modules.Common.Infrastructure.Middleware;
using ProjectSetup.Shared.Modules.Common.Startups.Extensions;

namespace ProjectSetup.BackOfficeApi.Startups.Base
{
    public class BackOfficeStartUp
    {
        readonly string allowedCORSOrigin = "AllowSpecificOrigin";

        readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        public BackOfficeStartUp(WebApplicationBuilder builder)
        {
            _configuration = builder.Configuration;
            _environment = builder.Environment;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddHttpContextAccessor();

            services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
            })
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });

            services.AddLocalization();
            services.AddScoped<ValidateModelAttribute>();
            services.AddEndpointsApiExplorer();

            if (_environment.IsDevelopment() || _environment.IsStaging())
            {
                services.AddCors(options =>
                {
                    options.AddPolicy(allowedCORSOrigin, builder =>
                    {
                        builder.SetIsOriginAllowed(static origin =>
                            {
                                if (string.IsNullOrEmpty(origin)) return false;
                                if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri)) return false;
                                return uri.Host is "localhost" or "127.0.0.1";
                            })
                            .AllowAnyHeader()
                            .AllowAnyMethod();
                    });
                });
            }
            else
            {
                var origins = _configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];
                services.AddCors(options =>
                    options.AddPolicy(allowedCORSOrigin, builder => builder.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));
            }

            services.AddSwaggerGen(options =>
            {
                options.CustomSchemaIds(type => type.FullName); // FullName avoids clashes between modules
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "ProjectSetup - BackOffice API", Version = "v1" });
                // Controllers of every surface live in the Shared library: only document this API's routes.
                options.DocInclusionPredicate((docName, apiDesc) =>
                    apiDesc.RelativePath?.StartsWith("api/backoffice/", StringComparison.OrdinalIgnoreCase) == true);
            });

            services.AddControllers(options =>
            {
                options.Filters.Add<ValidateModelAttribute>();
            })
            // Controllers live in the Shared library (Modules/<Module>/Controllers/{App,BackOffice}/V1).
            // The route prefix (api/app vs api/backoffice) keeps the surfaces separated.
            .AddApplicationPart(typeof(ProjectSetup.Shared.Modules.Common.Controllers.BaseController).Assembly)
            .AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
            });

            // Allows manual handling of invalid model state so every response uses the same ApiResponse envelope.
            services.Configure<ApiBehaviorOptions>(opt => { opt.SuppressModelStateInvalidFilter = true; });

            // Module registrations: every IBackOfficeStartup implementation (Startups/CommonBackOfficeStartUp.cs, Startups/ModulesBackOfficeStartUp.cs).
            services.ConfigureBackOfficeServices(_configuration);
        }

        public void Configure(WebApplication app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment() || env.IsStaging())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "BackOffice v1");
                    options.RoutePrefix = string.Empty; // Swagger UI at the root URL
                });
            }

            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
            });
            if (!env.IsDevelopment()) app.UseHttpsRedirection();
            app.UseRouting();
            app.UseCors(allowedCORSOrigin);
            app.UseObservabilityExceptionHandling();
            app.UseAuthorization();

            app.MapDefaultEndpoints();
            app.MapControllers();

            app.ConfigureBackOffice(_configuration);
        }
    }
}
