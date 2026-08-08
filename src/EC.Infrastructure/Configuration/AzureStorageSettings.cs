namespace EC.Infrastructure.Configuration;

public class AzureStorageSettings
{
    public string ConnectionString { get; set; } = string.Empty;

    public string ContainerName { get; set; } = "categories";
}
