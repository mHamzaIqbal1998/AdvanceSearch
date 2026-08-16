using System;
using System.Collections.Generic;
using System.Linq;
using EFT.HealthSystem;
using EFT.InventoryLogic;

namespace AdvanceSearch.Search;

/// <summary>
/// Defines all searchable item categories and their conditions.
/// Use @keyword syntax in the search bar to filter by category.
/// 
/// Examples:
///   @weapons   - Show all weapons
///   @meds      - Show all medical items
///   @fir       - Show only Found in Raid items
///   @heavybleed - Show items that cure heavy bleeding
///   @armor     - Show all armor items
///   @keys      - Show all keys
///   @money     - Show all currencies
/// </summary>
public static class ItemCategories
{
    public enum CategoryId
    {
        Weapons,
        Magazines,
        Ammo,
        Meds,
        FoodAndDrink,
        Melee,
        WeaponMods,
        Grenades,
        Barter,
        Rigs,
        Goggles,
        Containers,
        Armor,
        Info,
        Keys,
        Special,
        FoundInRaid,
        NotFoundInRaid,
        Money,
        CuresLightBleed,
        CuresHeavyBleed,
        CuresFracture,
        CuresConcussion,
        CuresPain,
        CuresBlackedLimb,
        GivesHydration,
        GivesEnergy,
        Backpacks,
        Headwear,
        Eyewear,
        Armband,
        Headphones,
    }

    /// <summary>
    /// Maps each category to a condition function that checks if an item belongs to it.
    /// </summary>
    public static readonly Dictionary<CategoryId, Func<Item, bool>> CategoryConditionMap = new()
    {
        { CategoryId.Weapons, item => item is Weapon },
        { CategoryId.Magazines, item => item is MagazineItemClass },
        { CategoryId.Ammo, item => item is AmmoItemClass || item is AmmoBox },
        { CategoryId.Meds, item => item is MedsItemClass && !(item is FoodItemClass) },
        { CategoryId.FoodAndDrink, item => item is FoodItemClass },
        { CategoryId.Melee, item => item is KnifeItemClass },
        { CategoryId.WeaponMods, item => item is Mod && !(item is Weapon) },
        { CategoryId.Grenades, item => item is ThrowWeapItemClass },
        { CategoryId.Barter, item => item is BarterItemItemClass },
        { CategoryId.Rigs, item => item is VestItemClass },
        { CategoryId.Goggles, item => item is VisorsItemClass },
        { CategoryId.Containers, item => item is SearchableItemItemClass || item is SimpleContainerItemClass },
        { CategoryId.Armor, item => item is ArmorItemClass },
        { CategoryId.Info, item => item is InfoItemClass },
        { CategoryId.Keys, item => item is KeyItemClass },
        { CategoryId.Special, item => item is SpecItemItemClass },
        { CategoryId.FoundInRaid, item => IsFoundInRaid(item) },
        { CategoryId.NotFoundInRaid, item => !IsFoundInRaid(item) },
        { CategoryId.Money, item => IsMoneyItem(item) },
        { CategoryId.CuresLightBleed, item => CanItemCure(item, EDamageEffectType.LightBleeding) },
        { CategoryId.CuresHeavyBleed, item => CanItemCure(item, EDamageEffectType.HeavyBleeding) },
        { CategoryId.CuresFracture, item => CanItemCure(item, EDamageEffectType.Fracture) },
        { CategoryId.CuresConcussion, item => CanItemCure(item, EDamageEffectType.Contusion) },
        { CategoryId.CuresPain, item => CanItemCure(item, EDamageEffectType.Pain) },
        { CategoryId.CuresBlackedLimb, item => CanItemCure(item, EDamageEffectType.DestroyedPart) },
        { CategoryId.GivesHydration, item => CanItemGive(item, EHealthFactorType.Hydration) },
        { CategoryId.GivesEnergy, item => CanItemGive(item, EHealthFactorType.Energy) },
        // New categories
        { CategoryId.Backpacks, item => item is BackpackItemClass },
        { CategoryId.Headwear, item => item is HeadwearItemClass },
        { CategoryId.Eyewear, item => item is VisorsItemClass },
        { CategoryId.Armband, item => item is ArmBandItemClass },
        { CategoryId.Headphones, item => item is HeadphonesItemClass },
    };

    /// <summary>
    /// Maps search keywords (typed after @) to their category.
    /// Multiple aliases are supported per category for convenience.
    /// </summary>
    public static readonly Dictionary<string, CategoryId> SearchTermMap = new()
    {
        // Weapons
        { "weapon", CategoryId.Weapons },
        { "weapons", CategoryId.Weapons },
        { "weap", CategoryId.Weapons },
        { "gun", CategoryId.Weapons },
        { "guns", CategoryId.Weapons },
        { "rifle", CategoryId.Weapons },
        { "pistol", CategoryId.Weapons },
        { "smg", CategoryId.Weapons },
        { "shotgun", CategoryId.Weapons },

        // Magazines
        { "magazine", CategoryId.Magazines },
        { "magazines", CategoryId.Magazines },
        { "mag", CategoryId.Magazines },
        { "mags", CategoryId.Magazines },

        // Ammo
        { "ammo", CategoryId.Ammo },
        { "ammunition", CategoryId.Ammo },
        { "bullet", CategoryId.Ammo },
        { "bullets", CategoryId.Ammo },
        { "round", CategoryId.Ammo },
        { "rounds", CategoryId.Ammo },

        // Meds
        { "med", CategoryId.Meds },
        { "meds", CategoryId.Meds },
        { "medication", CategoryId.Meds },
        { "medications", CategoryId.Meds },
        { "medical", CategoryId.Meds },
        { "heal", CategoryId.Meds },

        // Food & Drink
        { "food", CategoryId.GivesEnergy },
        { "energy", CategoryId.GivesEnergy },
        { "drink", CategoryId.GivesHydration },
        { "hydration", CategoryId.GivesHydration },
        { "water", CategoryId.GivesHydration },
        { "foodanddrink", CategoryId.FoodAndDrink },
        { "provisions", CategoryId.FoodAndDrink },

        // Melee
        { "melee", CategoryId.Melee },
        { "knife", CategoryId.Melee },
        { "knives", CategoryId.Melee },

        // Weapon Mods
        { "mod", CategoryId.WeaponMods },
        { "mods", CategoryId.WeaponMods },
        { "modification", CategoryId.WeaponMods },
        { "modifications", CategoryId.WeaponMods },
        { "attachment", CategoryId.WeaponMods },
        { "attachments", CategoryId.WeaponMods },
        { "scope", CategoryId.WeaponMods },
        { "grip", CategoryId.WeaponMods },
        { "suppressor", CategoryId.WeaponMods },
        { "silencer", CategoryId.WeaponMods },

        // Grenades
        { "grenade", CategoryId.Grenades },
        { "grenades", CategoryId.Grenades },
        { "nade", CategoryId.Grenades },
        { "nades", CategoryId.Grenades },
        { "throwable", CategoryId.Grenades },

        // Barter
        { "barter", CategoryId.Barter },
        { "junk", CategoryId.Barter },
        { "trade", CategoryId.Barter },

        // Rigs
        { "rig", CategoryId.Rigs },
        { "rigs", CategoryId.Rigs },
        { "vest", CategoryId.Rigs },
        { "chest", CategoryId.Rigs },

        // Goggles / Eyewear
        { "goggle", CategoryId.Goggles },
        { "goggles", CategoryId.Goggles },
        { "glasses", CategoryId.Goggles },
        { "eyewear", CategoryId.Eyewear },
        { "visor", CategoryId.Eyewear },

        // Containers
        { "container", CategoryId.Containers },
        { "containers", CategoryId.Containers },
        { "case", CategoryId.Containers },
        { "cases", CategoryId.Containers },

        // Armor
        { "armor", CategoryId.Armor },
        { "armors", CategoryId.Armor },
        { "plate", CategoryId.Armor },
        { "bodyarmor", CategoryId.Armor },

        // Info
        { "info", CategoryId.Info },
        { "intel", CategoryId.Info },
        { "document", CategoryId.Info },

        // Keys
        { "key", CategoryId.Keys },
        { "keys", CategoryId.Keys },
        { "keycard", CategoryId.Keys },

        // Special
        { "special", CategoryId.Special },
        { "quest", CategoryId.Special },

        // Found in Raid
        { "fir", CategoryId.FoundInRaid },
        { "foundinraid", CategoryId.FoundInRaid },
        { "found", CategoryId.FoundInRaid },

        // Not Found in Raid
        { "notfir", CategoryId.NotFoundInRaid },
        { "notfoundinraid", CategoryId.NotFoundInRaid },
        { "nonfir", CategoryId.NotFoundInRaid },

        // Money
        { "money", CategoryId.Money },
        { "cash", CategoryId.Money },
        { "currency", CategoryId.Money },
        { "roubles", CategoryId.Money },
        { "dollars", CategoryId.Money },
        { "euros", CategoryId.Money },

        // Medical - specific cures
        { "bandage", CategoryId.CuresLightBleed },
        { "lightbleed", CategoryId.CuresLightBleed },
        { "tourniquet", CategoryId.CuresHeavyBleed },
        { "heavybleed", CategoryId.CuresHeavyBleed },
        { "splint", CategoryId.CuresFracture },
        { "fracture", CategoryId.CuresFracture },
        { "concussion", CategoryId.CuresConcussion },
        { "painkiller", CategoryId.CuresPain },
        { "painkillers", CategoryId.CuresPain },
        { "pain", CategoryId.CuresPain },
        { "surgerykit", CategoryId.CuresBlackedLimb },
        { "surgery", CategoryId.CuresBlackedLimb },
        { "blackedlimb", CategoryId.CuresBlackedLimb },

        // New categories
        { "backpack", CategoryId.Backpacks },
        { "backpacks", CategoryId.Backpacks },
        { "bag", CategoryId.Backpacks },
        { "headwear", CategoryId.Headwear },
        { "helmet", CategoryId.Headwear },
        { "helmets", CategoryId.Headwear },
        { "hat", CategoryId.Headwear },
        { "armband", CategoryId.Armband },
        { "armbands", CategoryId.Armband },

        // Headphones / Headsets
        { "headset", CategoryId.Headphones },
        { "headsets", CategoryId.Headphones },
        { "headphone", CategoryId.Headphones },
        { "headphones", CategoryId.Headphones },
        { "earpiece", CategoryId.Headphones },
        { "ears", CategoryId.Headphones },
    };

    // Common money template IDs
    private const string RoubleTemplateId = "5449016a4bdc2d6f028b456f";
    private const string DollarTemplateId = "5696686a4bdc2da3298b456a";
    private const string EuroTemplateId = "569668774bdc2da2298b4568";

    private static bool IsMoneyItem(Item item)
    {
        return item.TemplateId == RoubleTemplateId ||
               item.TemplateId == DollarTemplateId ||
               item.TemplateId == EuroTemplateId;
    }

    private static bool IsFoundInRaid(Item item)
    {
        try
        {
            // Try MarkedAsSpawnedInSession first (this is what the game shows as FIR checkmark)
            return item.MarkedAsSpawnedInSession;
        }
        catch
        {
            // Fallback: try SpawnedInSession property
            try
            {
                return item.SpawnedInSession;
            }
            catch
            {
                return false;
            }
        }
    }

    private static bool CanItemCure(Item item, EDamageEffectType damageType)
    {
        if (!item.TryGetItemComponent(out HealthEffectsComponent healthComponent))
        {
            return false;
        }

        return healthComponent.AffectsAny(damageType);
    }

    private static bool CanItemGive(Item item, EHealthFactorType healthType)
    {
        if (!item.TryGetItemComponent(out HealthEffectsComponent healthComponent))
        {
            return false;
        }

        return healthComponent.HealthEffects.Any(x => x.Key == healthType && x.Value.Value > 0);
    }
}
