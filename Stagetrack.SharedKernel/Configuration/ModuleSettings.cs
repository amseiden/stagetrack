namespace Stagetrack.SharedKernel.Configuration;

public class ModuleSettings
{
    public string ModuleName { get; set; } = string.Empty;
    public string ConnectionString { get; set; } = string.Empty;
    public bool UseInMemoryDatabase { get; set; }
    public string ApiVersion { get; set; } = "v1";
    public CorsSettings Cors { get; set; } = new();
    public SwaggerSettings Swagger { get; set; } = new();
}

public class CorsSettings
{
    public string[] AllowedOrigins { get; set; } = Array.Empty<string>();
    public string[] AllowedMethods { get; set; } = Array.Empty<string>();
    public string[] AllowedHeaders { get; set; } = Array.Empty<string>();
}

public class SwaggerSettings
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Version { get; set; } = "v1";
    public bool EnableAnnotations { get; set; } = true;
} 