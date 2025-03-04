namespace GameApp_Frontend.Components.Common;

public static class BaseUrlProvider
{
    public static string GetApiBaseUrl(IConfiguration configuration)
    {
        var url = configuration["GameApi:Debug"]!;

        return (string.IsNullOrEmpty(url) ? null : url)!;
    }
}

