# UnityExplorerLoader

[English](#english) | [Русский](#русский)

---

## English

### What Is This Project?

**UnityExplorerLoader** is a [Unity Mod Manager (UMM)](https://www.nexusmods.com/site/mods/21) mod for **Pathfinder: Wrath of the Righteous** that loads [UnityExplorer](https://github.com/yukieiji/UnityExplorer) (an in-game runtime inspector and debugging suite for Unity) on demand.

### Why Use It?

- **Run UnityExplorer alongside Unity Mod Manager:** Normally, Unity games on Windows cannot cleanly run two separate mod loaders or injection frameworks at the same time (such as **Unity Mod Manager** alongside **BepInEx**, **MelonLoader**, or a standalone **Unity Doorstop** setup for UnityExplorer). Because competing loaders hook into the same startup entry point (typically via `winhttp.dll` / Doorstop proxying or conflicting Mono runtime bootstrap hooks), installing both causes them to overwrite each other or prevents the game from launching at all — forcing you to choose between UMM mods and UnityExplorer. **UnityExplorerLoader** eliminates this conflict at the root by loading the standalone UnityExplorer assemblies **directly inside Unity Mod Manager** as a regular UMM mod, so UMM remains the single loader and UnityExplorer runs side by side with all your UMM mods.
- **Lazy startup:** On game launch, the mod only registers its UMM callbacks (`OnToggle` and `OnGUI`) and does not start UnityExplorer until you explicitly enable the mod in the UMM menu, saving memory during normal gameplay when debugging tools are not needed.
- **Quick show/hide controls:** Once started, you can show or hide the UnityExplorer overlay from the mod's UMM settings panel (or hide it by toggling the mod off).
- **Decoupled `libs/` loading:** `UnityExplorer.STANDALONE.Mono.dll` and `UniverseLib.Mono.dll` are stored in the `libs/` directory and resolved dynamically via `AppDomain.CurrentDomain.AssemblyResolve`. You can swap or update UnityExplorer by replacing the `.dll` files in `Mods/UnityExplorerLoader/libs/` without rebuilding the mod.

> **Notes:**
> - While UnityExplorer is open, it changes the game's image contrast — hide the menu when you don't need it.
> - Hiding or toggling the mod off only hides the UI; fully unloading UnityExplorer from memory requires restarting the game.

### Usage

1. Launch **Pathfinder: Wrath of the Righteous** and open the Unity Mod Manager menu (`Ctrl+F10`).
2. Enable **UnityExplorer Loader** to initialize and open UnityExplorer.
3. Use the **Show/Hide UnityExplorer** button inside the mod's UMM panel to toggle visibility as needed.

### Building from Source

#### Prerequisites

- **Pathfinder: Wrath of the Righteous** with **Unity Mod Manager** installed
- .NET SDK / MSBuild capable of building `net472` (.NET Framework 4.7.2)

#### Build & Auto-Deploy

Pass the path to your game installation via the `WOTR_PATH` property (or set `WOTR_PATH` as an environment variable):

```bash
dotnet build UnityExplorerLoader.sln -p:WOTR_PATH="C:\Path\To\Pathfinder Second Adventure"
```

Building automatically executes the `DeployMod` MSBuild target, which copies `UnityExplorerLoader.dll`, `Info.json`, and `libs/` directly into `$(WOTR_PATH)\Mods\UnityExplorerLoader`.

### Repository Structure

- `UnityExplorerLoader/Main.cs` — UMM entry point (`UnityExplorerLoader.Main.Load`), `libs/` assembly resolver, UMM toggle and GUI handlers.
- `UnityExplorerLoader/Info.json` — UMM mod manifest.
- `UnityExplorerLoader/UnityExplorerLoader.csproj` — Project file (`net472`) and `DeployMod` post-build target.
- `UnityExplorerLoader/libs/` — `UnityExplorer.STANDALONE.Mono.dll` and `UniverseLib.Mono.dll`.

---

## Русский

### Что это за проект?

**UnityExplorerLoader** — это мод для **Pathfinder: Wrath of the Righteous** на базе [Unity Mod Manager (UMM)](https://www.nexusmods.com/site/mods/21), который позволяет запускать [UnityExplorer](https://github.com/yukieiji/UnityExplorer) (внутриигровой инспектор объектов и отладчик для Unity) по требованию.

### Зачем он нужен?

- **Параллельный запуск UnityExplorer и Unity Mod Manager:** Обычно в Unity-играх под Windows нельзя одновременно запустить два независимых загрузчика модов или инжектора (например, **Unity Mod Manager** вместе с **BepInEx**, **MelonLoader** или отдельной Doorstop-сборкой UnityExplorer). Поскольку конкурирующие загрузчики перехватывают одну и ту же точку входа при старте игры (через proxy-библиотеки вроде `winhttp.dll` / Unity Doorstop или конфликтующие хуки инициализации Mono-среды), их одновременная установка приводит к перезаписи загрузчика, ошибкам инициализации или к тому, что игра просто перестаёт запускаться — из-за чего приходится выбирать между модами на UMM и UnityExplorer. **UnityExplorerLoader** устраняет эту проблему на корню: он запускает standalone-версию UnityExplorer **напрямую из самого Unity Mod Manager** как обычный UMM-мод. В игре остаётся один загрузчик (UMM), и UnityExplorer работает параллельно со всеми остальными UMM-модами.
- **Отложенный запуск:** при старте игры мод лишь регистрирует обработчики UMM (`OnToggle` и `OnGUI`) и не запускает UnityExplorer, пока вы сами не включите мод в меню UMM — это экономит память во время обычной игры, когда инспектор не нужен.
- **Удобное управление окном:** после запуска видимость меню UnityExplorer можно быстро переключать кнопкой в панели мода в UMM (или скрывать выключением тумблера мода).
- **Отдельная папка `libs/`:** сборки `UnityExplorer.STANDALONE.Mono.dll` и `UniverseLib.Mono.dll` вынесены в подпапку `libs/` и подгружаются динамически через `AppDomain.CurrentDomain.AssemblyResolve`. Чтобы обновить UnityExplorer, достаточно заменить `.dll` в `Mods/UnityExplorerLoader/libs/` без пересборки самого мода.

> **Важно:**
> - Пока окно UnityExplorer открыто, оно меняет контрастность картинки — скрывайте его, когда оно не нужно.
> - Выключение или скрытие скрывает только интерфейс; полностью выгрузить UnityExplorer из памяти можно только перезапуском игры.

### Использование

1. Запустите **Pathfinder: Wrath of the Righteous** и откройте меню Unity Mod Manager (`Ctrl+F10`).
2. Включите **UnityExplorer Loader**, чтобы запустить и открыть UnityExplorer.
3. Используйте кнопку **Скрыть / Показать UnityExplorer** в интерфейсе мода в UMM, чтобы убирать или возвращать окно инспектора.

### Сборка из исходников

#### Требования

- Установленная игра **Pathfinder: Wrath of the Righteous** с **Unity Mod Manager**
- .NET SDK / MSBuild с поддержкой целевой платформы `net472` (.NET Framework 4.7.2)

#### Сборка и автодеплой

Укажите путь к папке с игрой через параметр `WOTR_PATH` (или задайте одноимённую переменную окружения):

```bash
dotnet build UnityExplorerLoader.sln -p:WOTR_PATH="C:\Path\To\Pathfinder Second Adventure"
```

После успешной сборки автоматически срабатывает MSBuild-таргет `DeployMod`, который копирует `UnityExplorerLoader.dll`, `Info.json` и содержимое `libs/` в `$(WOTR_PATH)\Mods\UnityExplorerLoader`.

### Структура репозитория

- `UnityExplorerLoader/Main.cs` — точка входа UMM (`UnityExplorerLoader.Main.Load`), загрузка зависимостей из `libs/`, обработчики переключения и GUI.
- `UnityExplorerLoader/Info.json` — манифест мода для UMM.
- `UnityExplorerLoader/UnityExplorerLoader.csproj` — файл проекта (`net472`) и таргет `DeployMod` для автоматического копирования мода в папку игры.
- `UnityExplorerLoader/libs/` — библиотеки `UnityExplorer.STANDALONE.Mono.dll` и `UniverseLib.Mono.dll`.
