// Ignore Spelling: TerrainTools Jotunn

using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using Jotunn.Configs;
using Jotunn.Entities;
using Jotunn.Extensions;
using Jotunn.Managers;
using Jotunn.Utils;
using Logging;
using System;
using System.Collections.Generic;
using System.Reflection;
using TerrainTools.Core;
using TerrainTools.Extensions;
using TerrainTools.Tools;
using UnityEngine;
using AdvancedHeightMap.API;

namespace TerrainTools;

[BepInPlugin(PluginGUID, PluginName, PluginVersion)]
[BepInDependency(Jotunn.Main.ModGuid, Jotunn.Main.Version)]
[BepInDependency("Searica.Valheim.AdvancedHeightMap", BepInDependency.DependencyFlags.SoftDependency)]
[NetworkCompatibility(CompatibilityLevel.VersionCheckOnly, VersionStrictness.Patch)]
[SynchronizationMode(AdminOnlyStrictness.IfOnServer)]
internal sealed class TerrainTools : BaseUnityPlugin
{
    internal const string Author = "Searica";
    public const string PluginName = "AdvancedTerrainModifiers";
    public const string PluginGUID = $"{Author}.Valheim.TerrainTools";
    public const string PluginVersion = "1.6.2";

    public static TerrainTools Instance;
    private static ConfigFileWatcher ConfigFileWatcher;

    #region Section Names

    private const string MainSection = "Global";
    private const string RadiusSection = "Radius";
    private const string SharpnessSection = "Sharpness";
    private const string ShovelSection = "Shovel";
    private const string HoeSection = "Hoe";
    private const string CultivatorSection = "Cultivator";

    internal bool UpdatePlugin = false;

    /// <summary>
    ///     Get the appropriate configuratin section based on PieceTable and fall back to MainSection if needed.
    /// </summary>
    /// <param name="pieceTable"></param>
    /// <returns></returns>
    private static string GetSectionName(string pieceTable)
    {
        if (pieceTable == PieceTables.Hoe) { return HoeSection; }
        if (pieceTable == PieceTables.Cultivator) { return CultivatorSection; }
        if (pieceTable == Shovel.ShovelPieceTable) { return ShovelSection; }
        return MainSection;
    }

    #endregion Section Names

    private ConfigEntry<float> placementCheckRadius;
    internal float PlacementCheckRadius => placementCheckRadius.Value;

    #region Tool Configs

    private ConfigEntry<bool> hoverInfoEnabled;
    internal bool IsHoverInforEnabled => hoverInfoEnabled.Value;

    /// <summary>
    ///     Dictionary of tool names to corresponding config entry that sets if they are enabled.
    /// </summary>
    private readonly Dictionary<string, ConfigEntry<bool>> ToolConfigEntries = new();

    internal bool IsToolEnabled(string toolName)
    {
        if (ToolConfigEntries.TryGetValue(toolName, out ConfigEntry<bool> configEntry))
        {
            return configEntry != null && configEntry.Value;
        }
        return false;
    }

    #endregion Tool Configs

    #region Radius Configs

    private ConfigEntry<bool> enableRadiusModifier;
    private ConfigEntry<KeyCode> radiusModKey;
    private ConfigEntry<float> radiusScrollScale;
    private ConfigEntry<float> maxRadius;
    internal bool IsEnableRadiusModifier => enableRadiusModifier.Value;
    internal float MaxRadius => maxRadius.Value;
    internal KeyCode RadiusKey => radiusModKey.Value;
    internal float RadiusScrollScale => radiusScrollScale.Value;

    #endregion Radius Configs

    #region Sharpness Configs

    private ConfigEntry<bool> enableSharpnessModifier;
    private ConfigEntry<KeyCode> hardnessModKey;
    private ConfigEntry<float> hardnessScrollScale;

    internal bool IsEnableSharpnessModifier => enableSharpnessModifier.Value;
    internal KeyCode SharpnessKey => hardnessModKey.Value;
    internal float SharpnessScrollScale => hardnessScrollScale.Value;

    #endregion Sharpness Configs

    private ConfigEntry<bool> enableShovel;
    internal bool IsShovelEnabled => enableShovel.Value;

    private static CustomLocalization Localization;
    public void Awake()
    {
        Instance = this;
        Log.Init(Logger);

        Localization = LocalizationManager.Instance.GetLocalization();
        //EmbeddedResourceBundle = AssetUtils.LoadAssetBundleFromResources("ImpactfulSkills.AssetsEmbedded.impactfulskills", typeof(ImpactfulSkills).Assembly);
        LocalizationLoader.LocalizationLoader.AddLocalizations(Instance, TerrainTools.PluginName, Localization);
    
        Config.DisableSaveOnConfigSet();
        SetUpConfigEntries();
        Config.Save();
        Config.SaveOnConfigSet = true;

        Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), harmonyInstanceId: PluginGUID);
        Game.isModded = true;

        PrefabManager.OnVanillaPrefabsAvailable += Shovel.CreateShovel;
        PieceManager.OnPiecesRegistered += InitManager.InitToolPieces;

        _ = GUIManager.Instance; // Fix rare NRE on shutdown
        ConfigFileWatcher = new(Config);

        // Update tools if config file reloaded
        ConfigFileWatcher.OnConfigFileReloaded += () =>
        {
            if (UpdatePlugin)
            {
                InitManager.UpdatePlugin(shouldSave: false);
            }
        };

        // Update tools if in-game config manager window is closed
        SynchronizationManager.OnConfigurationWindowClosed += () =>
        {
            if (UpdatePlugin)
            {
                InitManager.UpdatePlugin(shouldSave: true);
            }
        };

        // Update tools if in-game config manager window is closed
        SynchronizationManager.OnConfigurationSynchronized += (obj, args) =>
        {
            if (UpdatePlugin)
            {
                InitManager.UpdatePlugin(shouldSave: true);
            }
        };
    }

    public void OnDestroy()
    {
        Config.Save();
    }

    internal void SetUpConfigEntries()
    {
        Log.Verbosity = Config.BindConfigInOrder(
            MainSection,
            "Verbosity",
            Log.InfoLevel.Low,
            "Low will log basic information about the mod. Medium will log information that " +
            "is useful for troubleshooting. High will log a lot of information, do not set " +
            "it to this without good reason as it will slow Down your game.",
            synced: false
        );

        hoverInfoEnabled = Config.BindConfigInOrder(
            MainSection,
            "HoverInfo",
            true,
            "Set to true/enabled to show terrain height when using square terrain tools."
        );

        placementCheckRadius = Config.BindConfigInOrder(
            MainSection,
            nameof(placementCheckRadius),
            0.9f,
            "Dy default, when placing a terrain operation Valheim only checks if you are allowed to place it at the center of the operation. " +
            "AdvancedTerrainModifiers changes this so that the check is performed at the edges of the area the operation applies to, in order to prevent using a large radius to affect regions that you should not be able to. " +
            "This config setting controls how far along the radius that extra check is performed, so if you set it to 0, then you restore vanilla behaviour.",
            acceptableValues: new AcceptableValueRange<float>(0f, 1f),
            synced: true
        );

        enableRadiusModifier = Config.BindConfigInOrder(
            RadiusSection,
            "Radius Modifier",
            true,
            "Set to true/enabled to allow modifying the radius of terrain tools using the scroll wheel. " +
            "Note: Radius cannot be changed on square terraforming tools."
        );

        radiusModKey = Config.BindConfigInOrder(
            RadiusSection,
            "Adjust Radius Key",
            KeyCode.LeftShift,
            "Modifier key that must be held down when using scroll wheel to change the radius of terrain tools.",
            synced: false
        );

        radiusScrollScale = Config.BindConfigInOrder(
            RadiusSection,
            "Radius Scroll Speed",
            0.1f,
            "How much each tick of movement from the scroll wheel will change radius size."
            + " Larger magnitude means the radius will faster."
            + " Negative numbers will reverse the scroll direction to adjust the radius.",
            acceptableValues: new AcceptableValueRange<float>(-1f, 1f),
            synced: false
        );

        maxRadius = Config.BindConfigInOrder(
            RadiusSection,
            "Max Radius",
            10f,
            "Maximum radius of terrain tools.",
            acceptableValues: new AcceptableValueRange<float>(4f, 20f)
        );

        enableSharpnessModifier = Config.BindConfigInOrder(
            SharpnessSection,
            "Sharpness Modifier",
            true,
            "Set to true/enabled to allow modifying the hardness of terrain tools using the scroll wheel. " +
            "Note: Sharpness cannot be changed on square terraforming tools and tools that do not alter " +
            "ground height do not have a hardness."
        );

        hardnessModKey = Config.BindConfigInOrder(
            SharpnessSection,
            "Adjust Sharpness Key",
            KeyCode.LeftAlt,
            "Modifier key that must be held down when using scroll wheel to change the hardness of terrain tools.",
            synced: false
        );

        hardnessScrollScale = Config.BindConfigInOrder(
            SharpnessSection,
            "Sharpness Scroll Speed",
            0.3f,
            "How much each tick of movement from the scroll wheel will change sharpness."
            + " Larger magnitude means the sharpness will faster."
            + " Negative numbers will reverse the scroll direction to adjust the sharpness.",
            acceptableValues: new AcceptableValueRange<float>(-1f, 1f),
            synced: false
        );

        enableShovel = Config.BindConfigInOrder(
            ShovelSection,
            "Shovel",
            true,
            "Whether the shovel is craftable in-game. If Enabled then crafting is allowed."
            + " If Disabled then crafting new shovels is prevented but existing shovels are untouched."
        );
        enableShovel.SettingChanged += SetUpdatePlugin;

        foreach (string key in ToolConfigs.ToolConfigsMap.Keys)
        {
            ToolDB toolDB = ToolConfigs.ToolConfigsMap[key];

            ConfigEntry<bool> configEntry = Config.BindConfigInOrder(
                GetSectionName(toolDB.pieceTable),
                key,
                true,
                "Set to true/enabled to add this terrain tool. Set to false/disabled to remove it."
            );
            configEntry.SettingChanged += SetUpdatePlugin;
            ToolConfigEntries.Add(key, configEntry);
        }
    }

    /// <summary>
    ///     Event delegate to set flag that settings have been changed
    ///     that require updating plugin.
    /// </summary>
    /// <param name="obj"></param>
    /// <param name="e"></param>
    private void SetUpdatePlugin(object obj, EventArgs e)
    {
        UpdatePlugin = !UpdatePlugin || UpdatePlugin;
    }
}

