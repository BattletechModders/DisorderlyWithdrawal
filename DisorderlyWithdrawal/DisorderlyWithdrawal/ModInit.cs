using HBS.Logging;
using ModTek.Public;
using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace DisorderlyWithdrawal
{

    public class Mod
    {

        public const string HarmonyPackage = "us.frostraptor.DisorderlyWithdrawal";

        public static NullableLogger Log = NullableLogger.GetLogger("DisorderlyWithdrawal", NullableLogger.TraceLogLevel);
        public static string ModDir;
        public static ModConfig Config;

        public static readonly Random Random = new();

        public static void Init(string modDirectory)
        {
            ModDir = modDirectory;
            Log.Debug?.Log($"ModDir is:{modDirectory}");
            Assembly asm = Assembly.GetExecutingAssembly();
            FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(asm.Location);
            Log.Info?.Log($"Assembly version: {fvi.FileVersion}");

            try
            {
                string settingsFile = Path.Combine(modDirectory, "settings.json");
                using StreamReader reader = new(settingsFile);
                string settingsText = reader.ReadToEnd();
                Mod.Config = JsonConvert.DeserializeObject<ModConfig>(settingsText);
            }
            catch (Exception e)
            {
                Mod.Config = new ModConfig();
                Log.Warning?.Log($"Failed to read settings file!", e);
            }
            //Mod.Config.Init();
            Mod.Config.LogConfig();

            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), HarmonyPackage);
        }
    }
}
