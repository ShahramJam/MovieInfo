using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.XPath;

namespace MovieInfo.API.Extensions.DI;

public static class ApiVersioningExtensions
{
    public static IServiceCollection AddCustomApiVersioning(this IServiceCollection services)
    {
        var xmlDocs = Directory.GetFiles(AppContext.BaseDirectory, "MovieInfo.*.xml")
            .Select(XDocument.Load)
            .ToList();

        services.AddApiVersioning(options =>
        {
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;

            options.ApiVersionReader = ApiVersionReader.Combine(
                new UrlSegmentApiVersionReader(),
                new HeaderApiVersionReader("X-Api-Version")
            );
        })
        .AddMvc()
        .AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        })
        .AddOpenApi(options =>
        {
            // 1. Document-level metadata, Security Schemes & Controller tag descriptions
            options.Document.AddDocumentTransformer((document, context, cancellationToken) =>
            {
                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
                document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Paste your JWT token here (without the 'Bearer ' prefix)."
                };

                document.Tags ??= new HashSet<OpenApiTag>();

                var controllerSummaries = new Dictionary<string, string>
                {
                    ["Actors"] = "Manages actor records and paginated actor listings.",
                    ["Auth"] = "Handles user authentication and JWT token generation.",
                    ["Movies"] = "Manages movie records, detailed movie views, and movie-actor cast assignments.",
                    ["Reports"] = "Provides analytical reports and aggregated statistics for movies, actors, and genres.",
                    ["Reviews"] = "Manages user reviews associated with movies."
                };

                foreach (var (name, description) in controllerSummaries)
                {
                    var existingTag = document.Tags.FirstOrDefault(t => t.Name == name);
                    if (existingTag is not null)
                        existingTag.Description = description;
                    else
                        document.Tags.Add(new OpenApiTag { Name = name, Description = description });
                }

                return Task.CompletedTask;
            });

            // 2. Operation transformer (Action XML comments, [FromQuery] properties, security & error responses)
            options.Document.AddOperationTransformer((operation, context, cancellationToken) =>
            {
                XElement? memberElement = null;

                if (context.Description.ActionDescriptor is ControllerActionDescriptor descriptor)
                {
                    var memberId = GetMethodMemberId(descriptor.MethodInfo);
                    memberElement = xmlDocs
                        .Select(doc => doc.XPathSelectElement($"/doc/members/member[@name='{memberId}']"))
                        .FirstOrDefault(el => el is not null);

                    if (memberElement is not null)
                    {
                        operation.Summary = CleanXmlText(memberElement.Element("summary")?.Value);
                        operation.Description = CleanXmlText(memberElement.Element("remarks")?.Value);

                        // Map <response code="..."> descriptions
                        if (operation.Responses is not null)
                        {
                            foreach (var responseEl in memberElement.Elements("response"))
                            {
                                var code = responseEl.Attribute("code")?.Value;
                                if (code is not null && operation.Responses.TryGetValue(code, out var response))
                                {
                                    response.Description = CleanXmlText(responseEl.Value);
                                }
                            }
                        }
                    }
                }

                // Map <param> descriptions & examples (including [FromQuery] complex objects)
                if (operation.Parameters is not null)
                {
                    foreach (var param in operation.Parameters)
                    {
                        var paramEl = memberElement?.Elements("param")
                            .FirstOrDefault(p => string.Equals(p.Attribute("name")?.Value, param.Name, StringComparison.OrdinalIgnoreCase));

                        if (paramEl is not null)
                        {
                            param.Description = CleanXmlText(paramEl.Value);
                            var exampleAttr = paramEl.Attribute("example")?.Value;
                            if (!string.IsNullOrWhiteSpace(exampleAttr) && param is OpenApiParameter concreteParam)
                            {
                                concreteParam.Example = JsonValue.Create(exampleAttr);
                            }
                            continue;
                        }

                        // Fallback for flattened [FromQuery] properties (e.g., PaginationParams / MovieQueryParams)
                        var apiParam = context.Description.ParameterDescriptions
                            .FirstOrDefault(p => string.Equals(p.Name, param.Name, StringComparison.OrdinalIgnoreCase));

                        var containerType = apiParam?.ModelMetadata?.ContainerType;
                        var propName = apiParam?.ModelMetadata?.PropertyName;

                        if (containerType is not null && propName is not null)
                        {
                            var propMember = xmlDocs
                                .Select(doc => doc.XPathSelectElement($"/doc/members/member[@name='P:{containerType.FullName}.{propName}']"))
                                .FirstOrDefault(el => el is not null);

                            if (propMember is not null)
                            {
                                param.Description = CleanXmlText(propMember.Element("summary")?.Value);
                                var exampleText = CleanXmlText(propMember.Element("example")?.Value);
                                if (!string.IsNullOrWhiteSpace(exampleText) && param is OpenApiParameter concreteParam)
                                {
                                    concreteParam.Example = ParseExampleNode(exampleText, apiParam!.Type);
                                }
                            }
                        }
                    }
                }

                // Add 500 (and 401 + Bearer security requirement on [Authorize] endpoints) using ProblemDetails
                operation.Responses ??= [];
                var problemContent = new Dictionary<string, OpenApiMediaType>
                {
                    ["application/problem+json"] = new()
                    {
                        Schema = new OpenApiSchemaReference("ProblemDetails", context.Document)
                    }
                };

                operation.Responses.TryAdd("500", new OpenApiResponse
                {
                    Description = "Internal Server Error",
                    Content = problemContent
                });

                var endpointMetadata = context.Description.ActionDescriptor.EndpointMetadata;
                var hasAuthorize = endpointMetadata.OfType<IAuthorizeData>().Any();
                var hasAllowAnonymous = endpointMetadata.OfType<IAllowAnonymous>().Any();

                if (hasAuthorize && !hasAllowAnonymous)
                {
                    operation.Responses.TryAdd("401", new OpenApiResponse
                    {
                        Description = "Unauthorized",
                        Content = problemContent
                    });

                    operation.Security ??= [];
                    operation.Security.Add(new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = []
                    });
                }

                return Task.CompletedTask;
            });

            // 3. Schema transformer (DTO XML comments, positional record <param> tags, and JsonPatchDocument)
            options.Document.AddSchemaTransformer((schema, context, cancellationToken) =>
            {
                var type = context.JsonTypeInfo.Type;

                if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(JsonPatchDocument<>))
                {
                    schema.Type = JsonSchemaType.Array;
                    schema.Properties?.Clear();
                    schema.Items = new OpenApiSchema
                    {
                        Type = JsonSchemaType.Object,
                        Properties = new Dictionary<string, IOpenApiSchema>
                        {
                            ["op"] = new OpenApiSchema { Type = JsonSchemaType.String, Examples = [JsonValue.Create("replace")!] },
                            ["path"] = new OpenApiSchema { Type = JsonSchemaType.String, Examples = [JsonValue.Create("/title")!] },
                            ["value"] = new OpenApiSchema { Type = JsonSchemaType.String, Examples = [JsonValue.Create("New Title")!] }
                        }
                    };
                    return Task.CompletedTask;
                }

                // Generic-safe lookup for DTO type <summary> (e.g., PagedResult<T>)
                var lookupTypeName = type.IsGenericType
                    ? type.GetGenericTypeDefinition().FullName
                    : type.FullName;

                var typeMember = xmlDocs
                    .Select(doc => doc.XPathSelectElement($"/doc/members/member[@name='T:{lookupTypeName}']"))
                    .FirstOrDefault(el => el is not null);

                if (typeMember is not null)
                {
                    schema.Description ??= CleanXmlText(typeMember.Element("summary")?.Value);
                }

                // Map DTO property <summary> and <example> (supports both standard properties and positional record parameters)
                if (schema.Properties is not null)
                {
                    var ctorMember = xmlDocs
                        .Select(doc => doc.XPathSelectElement($"/doc/members/member[starts-with(@name, 'M:{type.FullName}.#ctor')]"))
                        .FirstOrDefault(el => el is not null);

                    foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                    {
                        var schemaProp = schema.Properties
                            .FirstOrDefault(p => string.Equals(p.Key, prop.Name, StringComparison.OrdinalIgnoreCase)).Value;

                        if (schemaProp is null) continue;

                        var propMember = xmlDocs
                            .Select(doc => doc.XPathSelectElement($"/doc/members/member[@name='P:{type.FullName}.{prop.Name}']"))
                            .FirstOrDefault(el => el is not null);

                        string? description = CleanXmlText(propMember?.Element("summary")?.Value);
                        string? exampleText = CleanXmlText(propMember?.Element("example")?.Value);

                        if (description is null && ctorMember is not null)
                        {
                            var paramEl = ctorMember.Elements("param")
                                .FirstOrDefault(p => string.Equals(p.Attribute("name")?.Value, prop.Name, StringComparison.OrdinalIgnoreCase));

                            if (paramEl is not null)
                            {
                                description = CleanXmlText(paramEl.Value);
                                exampleText ??= paramEl.Attribute("example")?.Value;
                            }
                        }

                        if (description is not null)
                        {
                            schemaProp.Description = description;
                        }

                        if (!string.IsNullOrWhiteSpace(exampleText) && schemaProp is OpenApiSchema concreteSchema)
                        {
                            concreteSchema.Examples = [ParseExampleNode(exampleText, prop.PropertyType)];
                        }
                    }
                }

                return Task.CompletedTask;
            });
        });

        return services;
    }

    public static WebApplication UseScalarWithVersioning(this WebApplication app)
    {
        app.MapOpenApi().WithDocumentPerVersion();

        app.MapScalarApiReference(options =>
        {
            options.WithTitle("MovieInfo API")
                   .WithTheme(ScalarTheme.BluePlanet)
                   .AddPreferredSecuritySchemes("Bearer").EnablePersistentAuthentication();
                   

            var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
            foreach (var description in provider.ApiVersionDescriptions)
            {
                options.AddDocument(
                    documentName: description.GroupName,
                    title: $"MovieInfo API {description.GroupName.ToUpperInvariant()}",
                    routePattern: "/openapi/{documentName}.json",
                    isDefault: description.GroupName == "v1"
                );
            }
        });

        return app;
    }

    private static string GetMethodMemberId(MethodInfo method)
    {
        var typeName = method.DeclaringType?.FullName;
        var parameters = method.GetParameters();
        if (parameters.Length == 0)
            return $"M:{typeName}.{method.Name}";

        var paramTypes = string.Join(",", parameters.Select(p => FormatTypeName(p.ParameterType)));
        return $"M:{typeName}.{method.Name}({paramTypes})";
    }

    private static string FormatTypeName(Type type)
    {
        if (!type.IsGenericType)
            return type.FullName ?? type.Name;

        var genericName = type.GetGenericTypeDefinition().FullName!.Split('`')[0];
        var genericArgs = string.Join(",", type.GetGenericArguments().Select(FormatTypeName));
        return $"{genericName}{{{genericArgs}}}";
    }

    private static string? CleanXmlText(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;
        return string.Join("\n", raw.Trim().Split('\n').Select(line => line.Trim()));
    }


    private static JsonValue ParseExampleNode(string raw, Type targetType)
    {
        var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

        if (underlyingType == typeof(int) && int.TryParse(raw, out var intVal))
            return JsonValue.Create(intVal)!;
        if (underlyingType == typeof(long) && long.TryParse(raw, out var longVal))
            return JsonValue.Create(longVal)!;
        if (underlyingType == typeof(double) && double.TryParse(raw, out var doubleVal))
            return JsonValue.Create(doubleVal)!;
        if (underlyingType == typeof(decimal) && decimal.TryParse(raw, out var decVal))
            return JsonValue.Create(decVal)!;
        if (underlyingType == typeof(bool) && bool.TryParse(raw, out var boolVal))
            return JsonValue.Create(boolVal)!;

        return JsonValue.Create(raw)!;
    }
}
