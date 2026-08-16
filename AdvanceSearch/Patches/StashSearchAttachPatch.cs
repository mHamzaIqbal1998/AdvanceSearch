using System;
using System.Linq;
using System.Reflection;
using EFT.UI;
using EFT.InventoryLogic;
using HarmonyLib;
using SPT.Reflection.Patching;
using AdvanceSearch.Search;
using AdvanceSearch.Config;
using TMPro;
using UnityEngine;

namespace AdvanceSearch.Patches;

/// <summary>
/// Hooks into StashSearchWindow.Show to detect the search field and track @keyword input.
/// The StashSearchWindow is EFT's native "Item Search" popup.
/// </summary>
internal class StashSearchWindowShowPatch : ModulePatch
{
    public static string CurrentSearchText = "";
    public static bool IsAdvanceSearch = false;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.DeclaredMethod(typeof(StashSearchWindow), nameof(StashSearchWindow.Show));
    }

    [PatchPostfix]
    public static void Postfix(TMP_InputField ____searchField)
    {
        ____searchField.onValueChanged.RemoveListener(OnFieldChanged);
        ____searchField.onValueChanged.AddListener(OnFieldChanged);
    }

    private static void OnFieldChanged(string text)
    {
        if (!string.IsNullOrEmpty(text) && text.Contains("@"))
        {
            CurrentSearchText = text.ToLower().Trim();
            IsAdvanceSearch = true;
        }
        else
        {
            CurrentSearchText = "";
            IsAdvanceSearch = false;
        }
    }
}

/// <summary>
/// Patches StashSearchWindow.method_27(Item, Boolean) → Boolean.
/// This is the game's item filter method that decides if an item appears in search results.
/// When @keywords are in the search text, we override the result with our category matching.
/// For normal text searches (no @), the game handles it as usual.
/// </summary>
internal class ItemFilterPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(StashSearchWindow), "method_27", new[] { typeof(Item), typeof(bool) });
    }

    [PatchPostfix]
    public static void Postfix(Item __0, ref bool __result)
    {
        if (!StashSearchWindowShowPatch.IsAdvanceSearch)
            return;

        string searchText = StashSearchWindowShowPatch.CurrentSearchText;
        if (string.IsNullOrEmpty(searchText))
            return;

        __result = IsItemMatch(__0, searchText);
    }

    private static bool IsItemMatch(Item item, string searchText)
    {
        string[] searchTerms = searchText.Split(',');
        bool hasPositiveMatch = false;
        bool hasPositiveTerms = false;

        foreach (var rawTerm in searchTerms)
        {
            var term = rawTerm.Trim(' ', ',', '.', '/', '\\');
            if (string.IsNullOrWhiteSpace(term)) continue;

            bool negate = term.StartsWith("!");
            if (negate)
            {
                term = term.Substring(1).Trim();
                if (string.IsNullOrWhiteSpace(term)) continue;
                if (MatchesSingleTerm(item, term)) return false;
            }
            else
            {
                hasPositiveTerms = true;
                if (MatchesSingleTerm(item, term))
                    hasPositiveMatch = true;
            }
        }

        if (!hasPositiveTerms) return true;
        return hasPositiveMatch;
    }

    private static bool MatchesSingleTerm(Item item, string term)
    {
        // @category search
        if (term.StartsWith("@"))
        {
            var category = term.Substring(1);
            if (string.IsNullOrEmpty(category)) return false;

            if (ItemCategories.SearchTermMap.TryGetValue(category, out var catId))
            {
                if (ItemCategories.CategoryConditionMap.TryGetValue(catId, out var condition))
                {
                    try { return condition(item); }
                    catch { return false; }
                }
            }
            return false;
        }

        // Plain text search
        try
        {
            var shortName = item.LocalizedShortName()?.ToLower();
            if (shortName != null && shortName.Contains(term)) return true;

            var fullName = item.LocalizedName()?.ToLower();
            if (fullName != null && fullName.Contains(term)) return true;
        }
        catch { }

        return false;
    }
}
