using BepInEx.Configuration;

namespace AdvanceSearch.Config;

/// <summary>
/// Configuration for Advance Search.
/// Accessible via BepInEx F12 config manager.
/// </summary>
internal static class AdvanceSearchConfig
{
    public static ConfigEntry<bool> ShowSearchNotifications;

    public static void InitConfig(ConfigFile config)
    {
        ShowSearchNotifications = config.Bind(
            "General",
            "Show Notifications",
            false,
            "Show in-game notification with result count after searching.");
    }
}
