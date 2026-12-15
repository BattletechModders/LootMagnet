using LootMagnet.Utils;
using ModTek.Public;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace LootMagnet
{
    public static class Mod
    {

        public const string HarmonyPackage = "us.frostraptor.LootMagnet";

        public static NullableLogger Log = NullableLogger.GetLogger("LootMagnet", NullableLogger.TraceLogLevel);
        public static string ModDir;
        public static ModConfig Config;
        public static ModConfig GlobalConfig;
        internal static ModText LocalizedText;

        public static readonly Random Random = new();


        public static void Init(string modDirectory, string settingsJSON)
        {
            Mod.ModDir = modDirectory;
            Log.Debug?.Log($"ModDir is:{modDirectory}");

            try
            {
                string settingsFile = Path.Combine(modDirectory, "settings.json");
                using StreamReader reader = new(settingsFile);
                string settingsText = reader.ReadToEnd();
                Mod.Config = JsonConvert.DeserializeObject<ModConfig>(settingsText);
                Mod.GlobalConfig = JsonConvert.DeserializeObject<ModConfig>(settingsText);
            }
            catch (Exception e)
            {
                Mod.Config = new ModConfig();
                Mod.Config.InitDefaultReputation();
                Log.Warning?.Log($"Failed to read settings file!", e);
            }
            Mod.Config.LogConfig();

            // Read localization
            string localizationPath = Path.Combine(modDirectory, "./localized_text.json");
            try
            {
                string jsonS = File.ReadAllText(localizationPath);
                Mod.LocalizedText = JsonConvert.DeserializeObject<ModText>(jsonS);
                Mod.Log.Info?.Log("Successfully read mod localization files.");
            }
            catch (Exception e)
            {
                Mod.LocalizedText = new ModText();
                Mod.Log.Error?.Log($"Failed to read localizations from: {localizationPath} due to error!", e);
            }
            Mod.LocalizedText.InitUnset();
            Mod.LocalizedText.LogConfig();

            Assembly asm = Assembly.GetExecutingAssembly();
            FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(asm.Location);
            Log.Info?.Log($"Assembly version: {fvi.FileVersion}");

            // Initialize custom components
            Mod.Log.Info?.Log($"INFO: Registering custom components!");
            CustomComponents.Registry.RegisterSimpleCustomComponents(Assembly.GetExecutingAssembly());

            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), HarmonyPackage);
        }

        public static void FinishedLoading()
        {
            try
            {
                // Integrate with C* mods
                CustomSalvageHelper.DetectAPI();
                CustomSettings.ModsLocalSettingsHelper.RegisterLocalSettings("LootMagnet", "Loot Magnet"
                  , LocalSettingsHelper.ResetSettings
                  , LocalSettingsHelper.ReadSettings
                  , LocalSettingsHelper.DefaultSettings
                  , LocalSettingsHelper.CurrentSettings
                  , LocalSettingsHelper.SaveSettings
                  );
                QuickSellHelper.InitMechLabInventoryAccess();
                QuickSellHelper.InitCustomShopInfrustructure();
            }
            catch (Exception e)
            {
                Mod.Log.Error?.Log("Failed to initialize CustomSalvageHelper, CustomSettings, or QuickSellHelper", e);
            }
        }

    }
}
