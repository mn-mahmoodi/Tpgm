using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Api.Configuration
{
    public class FileUploadOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            try
            {
                var methodInfo = context.MethodInfo;
                var parameters = methodInfo.GetParameters();

                var hasFileParameter = parameters.Any(p => p.ParameterType == typeof(IFormFile));
                if (!hasFileParameter)
                    return;

                if (operation.Parameters != null)
                {
                    var fileParams = operation.Parameters
                        .Where(p => parameters.Any(param =>
                            param.Name == p.Name &&
                            param.ParameterType == typeof(IFormFile)))
                        .ToList();

                    foreach (var param in fileParams)
                        operation.Parameters.Remove(param);
                }

                var formParams = parameters
                    .Where(p => p.GetCustomAttribute<FromFormAttribute>() != null ||
                               p.ParameterType == typeof(IFormFile))
                    .ToList();

                if (!formParams.Any())
                    return;

                var properties = new Dictionary<string, IOpenApiSchema>();
                var required = new HashSet<string>();

                foreach (var param in formParams)
                {
                    if (param.ParameterType == typeof(IFormFile))
                    {
                        properties[param.Name] = new OpenApiSchema
                        {
                            Type = JsonSchemaType.String,
                            Format = "binary"
                        };
                    }
                    else if (param.ParameterType == typeof(string) ||
                             (param.ParameterType.IsGenericType &&
                              param.ParameterType.GetGenericTypeDefinition() == typeof(Nullable<>) &&
                              param.ParameterType.GetGenericArguments()[0] == typeof(string)))
                    {
                        properties[param.Name] = new OpenApiSchema { Type = JsonSchemaType.String };
                    }
                    else if (param.ParameterType == typeof(bool) ||
                             (param.ParameterType.IsGenericType &&
                              param.ParameterType.GetGenericTypeDefinition() == typeof(Nullable<>) &&
                              param.ParameterType.GetGenericArguments()[0] == typeof(bool)))
                    {
                        properties[param.Name] = new OpenApiSchema { Type = JsonSchemaType.Boolean };
                    }
                    else
                    {
                        properties[param.Name] = new OpenApiSchema { Type = JsonSchemaType.String };
                    }

                    if (!param.HasDefaultValue &&
                        !param.ParameterType.IsGenericType &&
                        param.ParameterType != typeof(string))
                    {
                        required.Add(param.Name);
                    }
                }

                var requestBody = new OpenApiRequestBody
                {
                    Content = new Dictionary<string, OpenApiMediaType>
                    {
                        ["multipart/form-data"] = new OpenApiMediaType
                        {
                            Schema = new OpenApiSchema
                            {
                                Type = JsonSchemaType.Object,
                                Properties = properties,
                                Required = required
                            }
                        }
                    }
                };

                operation.RequestBody = requestBody;
            }
            catch
            {
            }
        }
    }
}
