# Библиотеки для сборки

Если проект собирается без доступа к установленной игре, положите сюда DLL из своей копии игры.
Эти файлы используются только при компиляции и не распространяются вместе с модом.

По умолчанию DLL берутся из установленной игры, если репозиторий находится в её папке `Mods/`.
Чтобы выбрать другую установку, укажите `GameRoot`, как описано в разделе
[«Сборка»](../../README.md#сборка). Параметры `GameManagedDir` и `BepInExCoreDir` позволяют
указать эти каталоги отдельно.

Из `BepInEx/core/`:

- `BepInEx.dll`
- `0Harmony.dll`

Из `Isolated Inhale_Data/Managed/`:

- `Assembly-CSharp.dll`
- `Newtonsoft.Json.dll`
- `UnityEngine.dll`
- `UnityEngine.CoreModule.dll`
- `UnityEngine.UI.dll`
- `Unity.TextMeshPro.dll`
