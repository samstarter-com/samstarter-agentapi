using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using SWI.SoftStock.ServerApps.AgentWebApi;
using SWI.SoftStock.ServerApps.DataModel2;

namespace SWI.SoftStock.AgentWebApi.IIS2
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddServicesApi(Configuration);

            services.AddMvc(x =>
            {
                x.EnableEndpointRouting = false;
            });
            services.AddApiVersioning(config =>
            {
                config.DefaultApiVersion = new ApiVersion(1, 0);
                config.AssumeDefaultVersionWhenUnspecified = true;
                config.ReportApiVersions = true;
                config.ApiVersionReader = new HeaderApiVersionReader("api-version");
            });
            services.AddRouting(x => x.LowercaseUrls = true);
            services.AddLoggingCustomized(Configuration);
            services.AddSwaggerGen();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory)
        {          
            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger();

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.),
            // specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
                c.DisplayOperationId();
            });

            app.UseRouting();

            app.MapWhen(context => context.Request.Path == "/healthz", branch => branch.Run(async context =>
            {
                context.Response.StatusCode = StatusCodes.Status200OK;
                await context.Response.WriteAsync("Healthy");
            }));

            app.MapWhen(context => context.Request.Path == "/livez", branch => branch.Run(async context =>
            {
                context.Response.StatusCode = StatusCodes.Status200OK;
                await context.Response.WriteAsync("Alive");
            }));

            app.MapWhen(context => context.Request.Path == "/readyz", branch => branch.Run(async context =>
            {
                try
                {
                    using var dbContext = context.RequestServices.GetRequiredService<MainDbContextFactory>().Create();
                    var isConnected = await dbContext.Database.CanConnectAsync(context.RequestAborted);
                    context.Response.StatusCode = isConnected ? StatusCodes.Status200OK : StatusCodes.Status503ServiceUnavailable;
                    await context.Response.WriteAsync(isConnected ? "Ready" : "Not Ready");
                }
                catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
                {
                }
                catch (Exception)
                {
                    context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                    await context.Response.WriteAsync("Not Ready");
                }
            }));

            app.UseMvc();
        }
    }
}
