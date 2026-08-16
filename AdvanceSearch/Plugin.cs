using BepInEx;
using BepInEx.Logging;
using AdvanceSearch.Config;
using AdvanceSearch.Patches;

namespace AdvanceSearch;

/// <summary>
/// Advance Search - Advanced stash search for SPT 4.0.13
/// Author: rana-hamza
/// 
/// Extends the game's native Item Search with @keyword category filtering.
/// Open Item Search (click the search/magnifying glass icon on stash), then type:
///   @weapons  - Show only weapons
///   @meds     - Show only medical items  
///   @fir      - Show only Found in Raid items
///   @armor, @ammo, @keys, @headset, and many more
/// </summary>
[BepInPlugin("com.rana-hamza.AdvanceSearch", "Advance Search", "1.0.0")]
public class Plugin : BaseUnityPlugin
{
    public static Plugin Instance;
    public static ManualLogSource Log;

    internal void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(this);

        Log = Logger;
        Log.LogInfo("Advance Search v1.0.0 by rana-hamza");

        AdvanceSearchConfig.InitConfig(Config);

        new StashSearchWindowShowPatch().Enable();
        new ItemFilterPatch().Enable();

        Log.LogInfo("Advance Search loaded! Use @keywords in Item Search.");
    }
}
