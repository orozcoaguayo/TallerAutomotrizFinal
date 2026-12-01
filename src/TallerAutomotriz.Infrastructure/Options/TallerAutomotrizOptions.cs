namespace TallerAutomotriz.Infrastructure.Options;

public sealed class TallerAutomotrizOptions
{
    public const string SectionName = "TallerAutomotriz";

    public string DefaultConnection { get; set; } =
        "Server=localhost\\SQLEXPRESS01;Database=TallerAutomotrizDB;Integrated Security=true;TrustServerCertificate=true;Encrypt=false;Connect Timeout=15;";

    public string DataProtectionKeysDirectory { get; set; } = "App_Data/DataProtectionKeys";
    public string DatabaseSettingsFilePath { get; set; } = "App_Data/database-connection.json";
    public string PreviousDatabaseSettingsFilePath { get; set; } = "App_Data/database-connection.previous.json";
    public string AdminFilePath { get; set; } = "App_Data/admin.json";
    public string SetupToken { get; set; } = string.Empty;

    public string Resolve(string path, string contentRootPath)
        => Path.IsPathRooted(path) ? path : Path.GetFullPath(Path.Combine(contentRootPath, path));
}