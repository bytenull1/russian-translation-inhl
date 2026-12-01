using System;
using System.Collections.Generic;
using System.ComponentModel;
using HarmonyLib;
using TMPro;
using UnityEngine.SceneManagement;
// ReSharper disable InconsistentNaming - this breaks Harmony patches.

namespace RussianTranslation
{
    /// <summary>
    /// Harmony patches, one nested class per feature so a game update that breaks one target
    /// disables only that feature (RussianTranslationPlugin.ApplyPatches).
    /// </summary>
    public static class Patches
    {
        [HarmonyPatch, Description("the Russian strings")]
        internal static class Strings
        {
            [ThreadStatic]
            private static bool _initializing;

            private static Scene _tableScene;
            private static Dictionary<string, string>? _initializedTable;

            [HarmonyPatch(typeof(LanguageSettingsMenu), nameof(LanguageSettingsMenu.Init))]
            [HarmonyPrefix]
            public static void LanguageSettingsMenu_Init_Prefix(out bool __state)
            {
                __state = _initializing;
                _initializing = true;
            }

            [HarmonyPatch(typeof(LanguageSettingsMenu), nameof(LanguageSettingsMenu.Init))]
            [HarmonyFinalizer]
            public static void LanguageSettingsMenu_Init_Finalizer(bool __state) => _initializing = __state;

            /// <summary>
            /// The game's one step from a language code to its string table. Russian is served
            /// here; every other code runs the original.
            /// </summary>
            [HarmonyPatch(typeof(ResourceLoader), nameof(ResourceLoader.GetTranslationData))]
            [HarmonyPrefix]
            public static bool ResourceLoader_GetTranslationData_Prefix(string index, ref Dictionary<string, string> __result)
            {
                if (index != RussianStrings.LanguageCode) return true;

                Scene scene = SceneManager.GetActiveScene();
                if (!_initializing || _initializedTable == null || _tableScene != scene)
                {
                    _initializedTable = RussianStrings.Build();
                    _tableScene = scene;
                }
                __result = _initializedTable;
                return false;
            }
        }

        [HarmonyPatch, Description("the Russian backpack slot label")]
        internal static class BackpackLabel
        {
            [HarmonyPatch(typeof(Translation), nameof(Translation.ApplyCurrentLanguage))]
            [HarmonyPostfix]
            public static void Translation_ApplyCurrentLanguage_Postfix(Translation __instance)
            {
                try
                {
                    if (__instance.Signature != "LBL_BACK") return;
                    SceneLoader loader = SceneLoader.Instance;
                    if (loader == null || loader.GlobalData.Settings.language != RussianStrings.LanguageCode) return;

                    // The public inventory uses the same key as the back buttons.
                    var parent = __instance.transform.parent;
                    if (parent == null || parent.name != "BackpackSlot" ||
                        __instance.GetComponentInParent<InventoryMenu>(true) == null) return;

                    TMP_Text label = __instance.GetComponent<TMP_Text>();
                    if (label != null) label.text = loader.GetTranslatedText("ITEM_BACKPACK");
                }
                catch (Exception ex)
                {
                    RussianTranslationPlugin.Log.LogWarning($"Could not translate the backpack slot label: {ex.Message}");
                }
            }
        }

        [HarmonyPatch, Description("the Russian button in the language menu")]
        internal static class Button
        {
            /// <summary>
            /// Runs once per scene (main menu, game) when the settings menus initialize.
            /// </summary>
            [HarmonyPatch(typeof(LanguageSettingsMenu), nameof(LanguageSettingsMenu.Init))]
            [HarmonyPostfix]
            public static void LanguageSettingsMenu_Init_Postfix(LanguageSettingsMenu __instance)
            {
                LanguageButton.Inject(__instance);
            }
        }
    }
}
