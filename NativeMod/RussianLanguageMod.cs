using UnityEngine;

namespace RussianTranslation;

public sealed class RussianLanguageMod : GameMod
{
    public override void OnMainMenuLoaded() => AddLanguageButtons();

    public override void OnGameLoaded(GameManager game) => AddLanguageButtons();

    public override void OnUnload() => LanguageButton.RemoveInjectedButtons();

    private void AddLanguageButtons()
    {
        foreach (LanguageSettingsMenu menu in Object.FindObjectsByType<LanguageSettingsMenu>(FindObjectsInactive.Include))
        {
            if (LanguageButton.Inject(menu, Context.LogWarning, Context.LogError))
            {
                Context.Log("Added Russian to the language menu.");
            }
        }
    }
}
