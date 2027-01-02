using System;
using System.Collections.Generic;
using HarmonyLib;
using Space;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
// ReSharper disable InconsistentNaming - this breaks Harmony patches.

namespace RussianTranslation;

/// <summary>
/// Harmony patch groups with separate rollback and explicit startup dependencies.
/// </summary>
internal static class Patches
{
    [HarmonyPatch]
    internal static class Strings
    {
        [ThreadStatic]
        private static bool _initializing;

        private static Scene _tableScene;
        private static Dictionary<string, string>? _initializedTable;

        [HarmonyPatch(typeof(LanguageSettingsMenu), nameof(LanguageSettingsMenu.Init), typeof(Player))]
        [HarmonyPrefix]
        public static void LanguageSettingsMenu_Init_Prefix(bool __runOriginal, out bool? __state)
        {
            __state = null;
            if (!__runOriginal) return;

            __state = _initializing;
            _initializing = true;
        }

        [HarmonyPatch(typeof(LanguageSettingsMenu), nameof(LanguageSettingsMenu.Init), typeof(Player))]
        [HarmonyFinalizer]
        public static void LanguageSettingsMenu_Init_Finalizer(bool? __state)
        {
            if (__state is bool wasInitializing) _initializing = wasInitializing;
        }

        /// <summary>
        /// The game's one step from a language code to its string table. Russian is served
        /// here; every other code runs the original.
        /// </summary>
        [HarmonyPatch(typeof(ResourceLoader), nameof(ResourceLoader.GetTranslationData), typeof(string))]
        [HarmonyPrefix]
        public static void ResourceLoader_GetTranslationData_Prefix(
            [HarmonyArgument(0)] string language, ref Dictionary<string, string> __result, ref bool __runOriginal)
        {
            if (!__runOriginal || language != RussianStrings.LanguageCode) return;

            try
            {
                Scene scene = SceneManager.GetActiveScene();
                if (!_initializing || _initializedTable is null || _tableScene != scene)
                {
                    _initializedTable = RussianStrings.Build();
                    _tableScene = scene;
                }

                __result = _initializedTable;
                __runOriginal = false;
            }
            catch (Exception ex)
            {
                RussianTranslationPlugin.Log.LogError(
                    $"Could not provide the Russian table. Using the game's language loader. {ex}");
            }
        }

        internal static void Reset()
        {
            _initializedTable = null;
            _tableScene = default;
        }
    }

    [HarmonyPatch]
    internal static class BackpackLabel
    {
        [HarmonyPatch(typeof(Translation), nameof(Translation.ApplyCurrentLanguage), new Type[0])]
        [HarmonyPostfix]
        public static void Translation_ApplyCurrentLanguage_Postfix(Translation __instance, bool __runOriginal)
        {
            if (!__runOriginal || __instance == null) return;

            try
            {
                if (__instance.Signature != "LBL_BACK") return;
                SceneLoader loader = SceneLoader.Instance;
                if (loader == null || loader.GlobalData.Settings.language != RussianStrings.LanguageCode) return;

                // The public inventory uses the same key as the back buttons.
                Transform parent = __instance.transform.parent;
                if (parent == null || parent.name != "BackpackSlot" ||
                    __instance.GetComponentInParent<InventoryMenu>(true) == null)
                {
                    return;
                }

                if (__instance.TryGetComponent(out TMP_Text label)) label.text = loader.GetTranslatedText("ITEM_BACKPACK");
            }
            catch (Exception ex)
            {
                RussianTranslationPlugin.Log.LogWarning($"Could not translate the backpack slot label: {ex.Message}");
            }
        }
    }

    [HarmonyPatch]
    internal static class VersionLabel
    {
        private static AccessTools.FieldRef<MainMenuCanvas, TMP_Text>? _versionLabel;

        [HarmonyPrepare]
        public static void Prepare()
        {
            _versionLabel = AccessTools.FieldRefAccess<MainMenuCanvas, TMP_Text>("versionLabel");
        }

        [HarmonyPatch(typeof(LanguageSettingsMenu), nameof(LanguageSettingsMenu.SelectLanguage), typeof(string))]
        [HarmonyPostfix]
        public static void LanguageSettingsMenu_SelectLanguage_Postfix(bool __runOriginal)
        {
            if (!__runOriginal || _versionLabel is null) return;

            try
            {
                // MainMenuCanvas.Start sets this caption directly, outside the Translation refresh.
                MainMenuCanvas canvas = UnityEngine.Object.FindAnyObjectByType<MainMenuCanvas>();
                SceneLoader loader = SceneLoader.Instance;
                MainMenuManager manager = MainMenuManager.Instance;
                if (canvas == null || loader == null || manager == null) return;

                TMP_Text label = _versionLabel(canvas);
                if (label != null)
                {
                    label.text = loader.GetTranslatedText("LBL_VERSION") + " " + Formatter.ToVersion(manager.GameVersion);
                }
            }
            catch (Exception ex)
            {
                RussianTranslationPlugin.Log.LogWarning($"Could not refresh the version label: {ex.Message}");
            }
        }
    }

    [HarmonyPatch]
    internal static class Button
    {
        /// <summary>
        /// Runs after the game initializes a language menu.
        /// </summary>
        [HarmonyPatch(typeof(LanguageSettingsMenu), nameof(LanguageSettingsMenu.Init), typeof(Player))]
        [HarmonyPostfix]
        public static void LanguageSettingsMenu_Init_Postfix(LanguageSettingsMenu __instance, bool __runOriginal)
        {
            if (__runOriginal && __instance != null && LanguageButton.Inject(
                    __instance, RussianTranslationPlugin.Log.LogWarning, RussianTranslationPlugin.Log.LogError))
            {
                RussianTranslationPlugin.Log.LogInfo(
                    $"Added Russian to the language menu ({__instance.gameObject.scene.name}).");
            }
        }
    }
}
