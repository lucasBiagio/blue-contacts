using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace BlueContacts.Api.OpenApi;

public sealed class BearerSecurityDocumentFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        foreach (var (path, pathItem) in swaggerDoc.Paths)
        {
            if (!path.StartsWith("/api/contacts", StringComparison.Ordinal)
                && !string.Equals(path, "/api/auth/me", StringComparison.Ordinal))
            {
                continue;
            }

            foreach (var operation in pathItem.Operations?.Values ?? Enumerable.Empty<OpenApiOperation>())
            {
                operation.Security ??= [];
                operation.Security.Add(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme, swaggerDoc, null)] = []
                });
            }
        }
    }
}
