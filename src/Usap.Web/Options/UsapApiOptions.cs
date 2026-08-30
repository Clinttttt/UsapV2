namespace Usap.Web.Options;

public sealed class UsapApiOptions
{
    public const string SectionName = "UsapApi";

    public string BaseUrl { get; init; } = string.Empty;

    public string UserHubPath { get; init; } = "/hubs/user";
}
