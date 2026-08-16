# Advance Search

**Author:** rana-hamza  
**Version:** 1.0.0  
**SPT Version:** 4.0.13  

Advanced category search for your SPT stash. Extends the game's native Item Search with powerful `@keyword` filtering.

## How to Use

1. Open your stash inventory
2. Click the **search icon** (magnifying glass) to open the Item Search window
3. Type any `@keyword` from the list below
4. Items matching the category will appear in the results

## Search Keywords

| Category | Keywords |
|----------|----------|
| Weapons | `@weapons` `@gun` `@guns` `@rifle` `@pistol` `@smg` `@shotgun` |
| Magazines | `@mag` `@mags` `@magazine` |
| Ammo | `@ammo` `@bullets` `@rounds` |
| Meds | `@meds` `@med` `@medical` `@heal` |
| Food | `@food` `@energy` |
| Drinks | `@drink` `@water` `@hydration` |
| Armor | `@armor` `@plate` `@bodyarmor` |
| Rigs | `@rig` `@rigs` `@vest` |
| Backpacks | `@backpack` `@backpacks` `@bag` |
| Headwear | `@helmet` `@headwear` `@hat` |
| Headphones | `@headset` `@headphones` `@earpiece` `@ears` |
| Weapon Mods | `@mods` `@attachment` `@scope` `@suppressor` |
| Grenades | `@grenade` `@nade` `@nades` |
| Keys | `@keys` `@key` `@keycard` |
| Containers | `@container` `@case` `@cases` |
| Barter | `@barter` `@junk` |
| Money | `@money` `@cash` `@roubles` `@dollars` `@euros` |
| Found in Raid | `@fir` `@foundinraid` |
| Not FIR | `@notfir` `@nonfir` |
| Info | `@info` `@intel` |
| Special/Quest | `@special` `@quest` |
| Melee | `@melee` `@knife` |
| Armbands | `@armband` |
| Eyewear | `@goggles` `@glasses` `@eyewear` |
| Light Bleed | `@bandage` `@lightbleed` |
| Heavy Bleed | `@tourniquet` `@heavybleed` |
| Fracture | `@splint` `@fracture` |
| Pain | `@painkiller` `@pain` |
| Surgery | `@surgery` `@surgerykit` |

## Advanced Features

- **Comma-separated** — Search multiple terms: `@weapons, @ammo`
- **Negation** — Exclude categories: `!@weapons` (shows everything except weapons)
- **Mixed search** — Combine text and categories: `@meds, salewa`

## Installation

Copy the `AdvanceSearch` folder to `[SPT]\BepInEx\plugins\`:
```
BepInEx/plugins/AdvanceSearch/AdvanceSearch.dll
```

## Requirements

- SPT 4.0.13
- BepInEx (included with SPT)

## Building from Source

1. Install .NET SDK 6.0+
2. Update `<SPTFolder>` in `AdvanceSearch.csproj` to your SPT path
3. Run: `dotnet build -c Release`
4. DLL auto-deploys to your SPT plugins folder

## License

MIT License
