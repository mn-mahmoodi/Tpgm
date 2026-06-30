using Microsoft.AspNetCore.Http;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Api.Configuration
{
    public class FileUploadSchemaFilter : ISchemaFilter
    {
        public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
        {
            if (context.Type == typeof(IFormFile) && schema is OpenApiSchema concreteSchema)
            {
                concreteSchema.Type = JsonSchemaType.String;
                concreteSchema.Format = "binary";
                concreteSchema.Description = "File upload";
            }
        }
    }
}
