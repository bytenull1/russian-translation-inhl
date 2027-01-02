# Русский перевод для Isolated Inhale

Мод добавляет русский в список языков Isolated Inhale. Для версии 0.9.1.1 есть архив для
встроенного загрузчика модов.

- Файлы игры не заменяются, поэтому обновление игры не ломает ни игру, ни перевод.
- Строка, которой ещё нет в переводе, показывается на английском.
- Удалять плагин безопасно, без него игра возвращается к английскому.

## Установка в 0.9.1.1

1. Распакуйте архив `Russian_Translation-*-native.zip` в папку с игрой. Файл `mod.json`
   должен оказаться в `Mods/RussianTranslation/`.
2. В главном меню откройте **Mods**, включите **Russian Translation** и подтвердите запуск
   кода мода. Закройте меню, чтобы применить изменения.
3. Выберите **Settings → Language → Russian**.

Встроенный загрузчик читает `Mods/RussianTranslation/Translations/Russian.json` и оставляет
непереведённые строки на английском. Для этого архива достаточно самой игры. Используйте
одну версию перевода на установку.

## Установка на сборках с поддержкой BepInEx

Если в версии 0.9.1.1 BepInEx сообщает об отсутствующих методах, см. [инструкцию по подключению библиотек Unity](https://github.com/bytenull1/map-builder-inhl/blob/exp/custom-loader/docs/compatibility-0.9.1.1.md). Для установки через встроенный загрузчик используйте отдельный архив из раздела выше.

Мод можно установить через менеджер модов (например, Thunderstore Mod Manager или r2modman), который автоматически установит `BepInExPack` и `INHL_EntrypointPatcher`, либо вручную:

1. Распакуйте соответствующий архив [BepInEx 5](https://github.com/BepInEx/BepInEx/releases/) в папку с игрой:
   - **Windows x64:** `BepInEx_win_x64_5.4.23.6.zip` рядом с `Isolated Inhale.exe`;
   - **Linux/macOS:** `BepInEx_linux_x64_5.4.23.6.zip` или `BepInEx_macos_universal_5.4.23.6.zip`, запускайте игру через `run_bepinex.sh`, указав в `executable_name` файл `.x86_64` или папку `.app`.
2. Распакуйте [архив перевода](https://github.com/bytenull1/russian-translation-inhl/releases/) в папку с игрой.
3. Запустите игру и выберите **Settings → Language → Russian**.

Выбор сохраняется вместе с остальными настройками игры. Язык можно сменить и в главном меню, и в
меню паузы.

### Состав архива

```text
<папка с игрой>/
├── BepInEx/
│   ├── patchers/
│   │   └── INHL.EntrypointPatcher.dll  # только в архиве на GitHub
│   └── plugins/
│       └── RussianTranslation.dll
├── icon.png
├── manifest.json
└── README.md
```

При ручной установке DLL без препатчера задайте в `BepInEx/config/BepInEx.cfg`:

```ini
[Preloader.Entrypoint]
Assembly = Assembly-CSharp.dll
Type = SceneLoader
Method = Awake
```

## Как работает версия для BepInEx

Кнопка **Russian** - копия кнопки языка из самой игры. Она стоит по алфавиту, между Romanian и
Spanish.

Плагин берёт английские строки игры и подменяет их русскими. Строки без перевода остаются на
английском.

Если в переводе есть строки, которых в игре больше нет, плагин их пропускает. Они перечисляются в
логе.

Перевод встроен в DLL. Каждый раз, когда загружается плагин, он пишет сводку в
`BepInEx/LogOutput.log`:

```
[Info   :Russian Translation] Russian: 715/715 strings translated (0 in English, 0 obsolete, 0 placeholder warnings) from built-in translation.
```

Часть текста зашита в код игры (например, "Couldn't load selected save file"). Его нет в языковых файлах, поэтому он не переводится ни на один язык, и этот плагин тоже его не переводит.

## Для переводчиков

Исходник перевода - [`RussianTranslation/Resources/Russian.json`](RussianTranslation/Resources/Russian.json).
Формат тот же `ключ: текст`, что и у языковых файлов игры, и порядок ключей тот же, что в английском
файле игры.

**Проверка правок без пересборки:** для встроенного загрузчика замените
`Mods/RussianTranslation/Translations/Russian.json` и перезапустите игру. Для BepInEx положите
свой `Russian.json` рядом с `RussianTranslation.dll`.
Плагин возьмёт перевод из него, а не встроенный. Чтобы загрузить правки, снова нажмите **Russian**
в меню языков - перезапускать игру не нужно. Если файл не читается (например, ошибка в JSON), в логе
будет сообщение об ошибке, а игра переключится на встроенный перевод.

**Сохраняйте разметку:**

| Разметка | Что это | Правило |
| --- | --- | --- |
| `<Key>`, `<Task>`, `<Error>`, `<Command>`, `<Inactive>`, `<Tutorial>`, `<Secret>`, `<Scary>` ... `</>` | цвета игры | Можно переставлять. Оставляйте там же, где они стоят в английском. Каждый закрывается `</>`. Без тега пропадёт только цвет. |
| `<color=#...>`, `</color>`, `<b>`, `</b>` | TextMeshPro | То же, что и выше. |
| `<Credits>`, `<Name>`, `<Nickname>`, `<Value>`, `<KeyBind>`, `<Index>`, `<SaveName>`, `<Success>`, `<0>`...`<5>` | значения, которые подставляет игра | Ровно те же, что в английском. Без нужного значение пропадёт, лишнее покажется как текст. |
| `CMDS_*` | слова, которые игрок пишет боту | Делайте их короткими и непохожими друг на друга. Бот принимает совпадение примерно от 70%. |

**Отчёт после обновления игры в версии для BepInEx:**

1. Установите `WriteReport = true` в `BepInEx/config/com.bytenull1.russiantranslation.cfg`.
2. Запустите игру и выберите русский. Если остались непереведённые ключи, рядом с DLL появится
   `untranslated.json` с их английским текстом.
3. Переведите эти ключи в `Russian.json`. Проверьте и английский текст, изменившийся у
   существующих ключей: плагин такое не замечает.

**Перед коммитом запустите линтер:**

```bash
python tools/check_translation.py
```

Для проверки форматирования C# перед каждым коммитом один раз включите hook из репозитория:

```bash
git config core.hooksPath .githooks
```

Он проверяет только подготовленные к коммиту `.cs`-файлы. Запустить его вручную:
`git hook run pre-commit`.

Чтобы сверить перевод с английским текстом установленной версии игры, экспортируйте `English.json`
через UnityPy. Скачайте скрипт `tools/export_unity_assets.py` из репозитория
[YourBuddy](https://github.com/bytenull1/yourbuddy-inhl). В командах ниже замените
`<export-script>` на путь к скачанному скрипту, `<game-data>` на путь к папке
`Isolated Inhale_Data` установленной игры, а `<output-dir>` на путь к выбранной папке экспорта.
Запустите линтер из корня репозитория перевода.

```bash
python -m pip install UnityPy==1.25.3
python "<export-script>" images "<game-data>" "<output-dir>"
python tools/check_translation.py --english "<output-dir>/English.json"
```

Режим `images` выгружает текстуры вместе с `English.json`. Если английский файл уже есть,
передайте его путь в `--english`. Линтер сообщит об отсутствующих и устаревших ключах
и о несовпадении подстановок.

## Сборка

Для архива под встроенный загрузчик укажите папку чистой установки v0.9.1.1.

```powershell
dotnet build NativeMod/RussianTranslation.Native.csproj -c Release -t:PackageNative "-p:GameRoot=C:\Games\Isolated Inhale"
```

Цель создаёт `dist/Russian_Translation-*-native.zip` для ручной установки через папку игры.
В него входят DLL мода, `mod.json`, перевод, иконка и документация. [Текущие правила установки
менеджера Thunderstore для Isolated Inhale](https://github.com/thunderstore-io/ecosystem-schema/blob/master/games/data/isolated-inhale.yml)
поддерживают BepInEx. Архив для встроенного загрузчика можно разместить в GitHub Releases.

### Сборка версии для BepInEx

Перед сборкой закройте игру. Если репозиторий находится в папке `Mods/` установленной игры,
путь к игре определяется автоматически. Для репозитория в другом месте укажите корневую
папку игры через `GameRoot`.

```powershell
dotnet build RussianTranslation/RussianTranslation.slnx -c Release "-p:GameRoot=C:\Games\Isolated Inhale"
```

При успешной сборке решения `RussianTranslation.dll` копируется в `BepInEx/plugins/`,
а `INHL.EntrypointPatcher.dll` — в `BepInEx/patchers/`. Чтобы собрать только перевод,
укажите `RussianTranslation/RussianTranslation.csproj`.

Для сборки из Visual Studio задайте переменную окружения `GameRoot` перед запуском IDE.
Успешная сборка всегда устанавливает DLL в игру, если `GameRoot` указывает на установку
Isolated Inhale с BepInEx; без установленной игры установка пропускается. Для сборки без
установленной игры можно использовать [локальные библиотеки](RussianTranslation/lib/README.md).

## Прошлые переводчики

Русский текст основан на переводе игры от **L1th1** (Discord: `l1th1`) и **DAVEKRA** (Discord: 
`dmutro1250`) и адаптирован под актуальные версии.

## Мои другие моды

- [YourBuddy](https://github.com/bytenull1/yourbuddy-inhl) - добавляет в игру НПС напарника, похожего на
  реального игрока.
