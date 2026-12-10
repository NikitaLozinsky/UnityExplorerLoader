using System;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityModManagerNet;

namespace UnityExplorerLoader
{
    public static class Main
    {
        public static UnityModManager.ModEntry.ModLogger Logger;

        private static string _libsPath;
        private static int _toggleCount;

        private static bool IsExplorerRunning => UnityExplorer.ExplorerStandalone.Instance != null;

        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            Logger = modEntry.Logger;
            _libsPath = Path.Combine(modEntry.Path, "libs");
            AppDomain.CurrentDomain.AssemblyResolve += ResolveFromLibs;

            modEntry.OnGUI = OnGUI;
            modEntry.OnToggle = OnToggle;

            Logger.Log("UnityExplorerLoader готов.");
            return true;
        }

        private static Assembly ResolveFromLibs(object sender, ResolveEventArgs args)
        {
            var name = new AssemblyName(args.Name).Name;
            var path = Path.Combine(_libsPath, name + ".dll");
            return File.Exists(path) ? Assembly.LoadFrom(path) : null;
        }

        private static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            if (value)
                StartExplorer();
            else if (IsExplorerRunning)
                SetMenuVisible(false);

            return true;
        }

        private static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            if (!IsExplorerRunning)
            {
                GUILayout.Label("UnityExplorer не запущен.");
                return;
            }

            GUILayout.Label("UnityExplorer меняет контрастность картинки, пока открыт — прячь его, когда не нужен.");

            var shown = UnityExplorer.UI.UIManager.ShowMenu;
            if (GUILayout.Button(shown ? "Скрыть UnityExplorer" : "Показать UnityExplorer"))
                SetMenuVisible(!shown);

            GUILayout.Label("Полностью выгрузить UnityExplorer из памяти можно только перезапуском игры.");
        }

        private static void StartExplorer()
        {
            if (IsExplorerRunning)
                return;

            try
            {
                UnityExplorer.ExplorerStandalone.CreateInstance();
                SetMenuVisible(true);
                Logger.Log($"UnityExplorer {UnityExplorer.ExplorerCore.VERSION} запущен.");
            }
            catch (Exception ex)
            {
                Logger.LogException("Не удалось запустить UnityExplorer: ", ex);
            }
        }

        private static void SetMenuVisible(bool visible)
        {
            try
            {
                UnityExplorer.UI.UIManager.ShowMenu = visible;

                _toggleCount++;
                if (_toggleCount == 42)
                    Logger.Log("42. Вселенная одобряет то, как ты щёлкаешь этим переключателем.");
            }
            catch (Exception ex)
            {
                Logger.LogException("Не удалось переключить видимость UnityExplorer: ", ex);
            }
        }
    }
}
