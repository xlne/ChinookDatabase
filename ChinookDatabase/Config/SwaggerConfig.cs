using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ChinookDatabase.Config;

public static class SwaggerConfig
{
    public static void ConfigureSwagger(SwaggerGenOptions options)
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Chinook Database API",
            Version = "v1",
            Description = "An API for data handling of the Chinook Database"
        });
          
        options.EnableAnnotations();
    }
}
