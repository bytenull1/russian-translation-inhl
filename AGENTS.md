# AGENTS.md - rules for AI agents in this repository

**Russian Translation** is a BepInEx 5 plugin for *Isolated Inhale* (Unity v6000.6.5, Mono).
It adds Russian to the game's language menu. See [README.md](README.md) for installation,
translation editing, and builds.

---

## 1. Where knowledge lives

- For implementation details, start with the relevant source file below and the translation invariants.
- **Evidence in the game folder.** Use `BepInEx/LogOutput.log` and, when present, the
  `untranslated.json` report next to the plugin DLL.

| File | Role |
| --- | --- |
| `RussianTranslation/Patches.cs` | Harmony groups for the string table, language button, and backpack slot caption. |
| `RussianTranslation/RussianStrings.cs` | English and Russian overlay, validation, log summary, and `untranslated.json`. |
| `RussianTranslation/LanguageButton.cs` | Clones a language button for Russian. |
| `RussianTranslation/Resources/Russian.json` | The translation embedded in the DLL. |
| `tools/check_translation.py` | Translation linter. CI runs it without `--english`. |

---

## 2. Debugging

- **Evidence first.** Read the relevant code, translation tables, and logs before proposing a
  mechanism. Cite the affected keys, log lines, or `file:line`.
- **Trace the failure.** Distinguish the symptom, mechanism, root cause, and contributing defects.
  Check whether the proposed cause accounts for all the evidence and note any uncertainty.
- **Verification is separate from implementation.** Confirm a fix with a check or capture
  that exercises the changed behavior; passing unrelated checks or a successful build is not
  confirmation. If no existing check covers the change, report it as unverified; add a test
  only when durable regression coverage is warranted.
  When logs are the verification signal, name the expected line and the line that would disprove
  the fix. Report which checks were offline and which ran in the game.
- **Do not guess against failed probes.** After a probe fails because an input shape,
  path, or flag was assumed rather than verified, inspect the actual input or the owning
  documentation before retrying. Repeated speculative variants are not progress.

For non-trivial investigations, lead with the best-supported conclusion and label it as
verified, a hypothesis, or an unresolved contradiction. Provide evidence, root causes when
confirmed, proposed fixes, expected and falsifying validation signals, and docs to update.
Do not present a partial explanation as the verdict.

For small edits or short questions, give the answer and the evidence it rests on.

### Translation invariants

- A missing key in `SceneLoader.GetTranslatedText` shows `NO_DATA`, so
  Russian overlays the complete English table.
- Only keys present in English reach the table. `AssistanceBot.LoadCommandTranslations` turns every
  `CMDS_*` key into a bot command, so a stale key would create a phantom command.
- Catch and log patch failures so the game can keep running. Fall back to English or omit the
  Russian language button as appropriate.
- Preserve the language code `Russian` because the game saves it in settings. The game falls back
  to English when it cannot resolve that code, which makes uninstalling safe.

---

## 3. Code conventions

- Prefer direct calls, typed HarmonyX injection, and startup-bound typed accessors. Keep repeated
  reflection out of patches.
- Keep translation state typed and JSON at file boundaries. Preserve the shipped translation
  format, diagnostics file, and English fallback.
- For null-forgiving operators, document the guard the compiler cannot see. On `UnityEngine.Object`
  subclasses, always use `== null` / `!= null` so destroyed objects are handled correctly; never use
  `?.`, `??`, `is null`, `is not null`, or `{ }` property patterns (which `UNT0029` misses).
- Keep nullable analysis and warnings as errors.
- Write idiomatic C# using features supported by the target project. Prefer
  established C# patterns over direct translations from C++, Java, or Python;
  use pattern matching, target-typed `new`, and collection expressions where clear.
- Extract repeated logic into helper, extension, or generic methods. Avoid
  abstractions that couple unrelated code or obscure a simple operation.
- Use generics, delegates (`Func<>`, `Action<>`), and lambdas where they improve
  readability. Avoid deeply nested lambdas and capturing lambdas or delegate
  allocations in repeated or per-frame code.
- Keep comments short. Use plain capitalization in comments and documentation.
- Use Allman braces, required for nested control flow and all branches when any branch uses braces.
  A single simple guard such as `if (x) return;` can fit on one line within 120 columns.
- Preserve UTF-8 without BOM and LF when editing tracked text, and never use `Set-Content` because
  it can change the encoding.
- Put long Python code in a script file to avoid shell quoting and heredoc parsing problems.

**Match verification to the change.** Build Debug and Release for code or build changes with
`dotnet build RussianTranslation/RussianTranslation.csproj -c Debug` and `-c Release`.
Run `python tools/check_translation.py --english English.json` for code, build, or translation
changes when the English table is available locally. Otherwise run `python tools/check_translation.py`.
In your reply, report what you ran and any relevant checks still pending.

Agents may launch or operate the game only on explicit user request.

---

## 4. Documentation rules

Docs describe current behavior for players and contributors. Explain why a rule exists and what
breaks if it is violated. Use short sentences, keep the text concise, and remove stale text when
editing a topic.

Keep verification status, dated work notes, session markers such as “fixed on …” or “round 3,”
playtest and capture references, and pending test plans in the task reply. Keep committed docs and
code comments focused on current behavior. Update the README when a change affects its player,
translator, or build instructions. Keep its anchors stable or update the incoming links.
