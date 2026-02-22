using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

namespace DocumentManagemenet.Core.Dependency;

public static class DeveloperPipeline
{
    public static WebApplication UseDeveloperPipeline(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
            return app;

        app.UseDeveloperExceptionPage();

        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Heimdall Project API");
            c.RoutePrefix = "swagger";
            c.DisplayRequestDuration();
        });

        return app;
    }
}
