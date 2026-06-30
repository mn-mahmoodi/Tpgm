using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

namespace Api.Configuration;

public static class SwaggerConfiguration
{
    public static void Configure(SwaggerGenOptions options)
    {
        options.SwaggerDoc("v1", new OpenApiInfo { Title = "TPGM API", Version = "v1" });

        // ===== تعریف Security Scheme =====
        var securityScheme = new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Description = "مقدار هدر Authorization را وارد کنید.\n" +
                          "مثال: Bearer eyJhbGciOiJ...\n\n" +
                          "نکته: کل مقدار (شامل Bearer) را وارد کنید.",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer",
            BearerFormat = "JWT"
        };

        options.AddSecurityDefinition("Bearer", securityScheme);

        // ===== افزودن Security Requirement =====
        options.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecuritySchemeReference("Bearer", doc, null),
                new List<string>() // هیچ Scope ای لازم نیست
            }
        });

        // ===== پیکربندی آپلود فایل =====
        options.MapType<IFormFile>(() => new OpenApiSchema
        {
            Type = JsonSchemaType.String,
            Format = "binary"
        });

        // اگر فیلترهای سفارشی دارید، آنها را فعال کنید
        // options.SchemaFilter<FileUploadSchemaFilter>();
        // options.OperationFilter<FileUploadOperationFilter>();

        // ===== مستندسازی XML =====
        var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        if (File.Exists(xmlPath))
        {
            options.IncludeXmlComments(xmlPath);
        }
    }
}