using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace RussianTranslation
{
    /// <summary>
    /// Adds Russian to Isolated Inhale's language menu. Strings the translation lacks stay in
    /// English. No game files are replaced. See README.md.
    /// </summary>
    [BepInPlugin(Guid, "Russian Translation", "1.0.2")]
    public sealed class RussianTranslationPlugin : BaseUnityPlugin
    {
        public const string Guid = "com.bytenull1.russiantranslation";

        private static ManualLogSource? _log;
        /// <summary>
        /// The plugin's logger; anything logging before Awake gets a stand-in source.
        /// </summary>
        public static ManualLogSource Log => _log ??= BepInEx.Logging.Logger.CreateLogSource("RussianTranslation");

        /// <summary>
        /// The folder holding the DLL. A Russian.json there overrides the embedded translation.
        /// </summary>
        public static string PluginDirectory { get; private set; } = Paths.PluginPath;

        private static ConfigEntry<bool>? _writeReport;
        public static bool WriteReport => _writeReport != null && _writeReport.Value;

        private readonly List<Harmony> _patchGroups = [];

        private void Awake()
        {
            _log = Logger;
            PluginDirectory = Path.GetDirectoryName(Info.Location) ?? Paths.PluginPath;
            _writeReport = Config.Bind("General", "WriteReport", false,
                "When Russian loads with missing strings, write their English text to untranslated.json " +
                "next to the plugin. For translators after a game update.");
            ApplyPatches();
        }

        private void ApplyPatches()
        {
            bool stringsApplied = ApplyPatchGroup(typeof(Patches.Strings), Guid);
            int applied = stringsApplied ? 1 : 0;
            if (ApplyPatchGroup(typeof(Patches.BackpackLabel), Guid + ".BackpackLabel")) applied++;
            if (stringsApplied)
            {
                if (ApplyPatchGroup(typeof(Patches.Button), Guid + ".Button")) applied++;
            }
            else
            {
                Logger.LogWarning("Skipped the Russian language button because the string patches failed.");
            }

            if (applied == 3) Logger.LogInfo("All 3 patch groups applied.");
            else Logger.LogWarning($"{applied} of 3 patch groups applied - see errors above.");
        }

        private bool ApplyPatchGroup(Type group, string owner)
        {
            // A class processor can fail after patching an earlier target in the same group.
            Harmony harmony = new(owner);
            _patchGroups.Add(harmony);
            try
            {
                if (harmony.CreateClassProcessor(group).Patch() is not { Count: > 0 })
                {
                    throw new InvalidOperationException("HarmonyX did not apply any patches.");
                }
                return true;
            }
            catch (Exception ex)
            {
                string feature = group.GetCustomAttribute<DescriptionAttribute>()?.Description ?? group.Name;
                Logger.LogError($"Patch group '{group.Name}' could not fully enable {feature}: {ex}");
                if (TryUnpatch(harmony)) _patchGroups.Remove(harmony);
                return false;
            }
        }

        private bool TryUnpatch(Harmony harmony)
        {
            try
            {
                harmony.UnpatchSelf();
                return true;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Could not remove patches owned by '{harmony.Id}': {ex}");
                return false;
            }
        }

        private void OnDestroy()
        {
            foreach (Harmony harmony in _patchGroups) TryUnpatch(harmony);
            _patchGroups.Clear();
            Patches.Strings.Reset();
            LanguageButton.RemoveInjectedButtons();
        }
    }
}
