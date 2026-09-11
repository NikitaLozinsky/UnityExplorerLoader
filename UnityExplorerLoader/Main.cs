using System;
using UnityModManagerNet;

namespace UnityExplorerLoader
{
    public static class Main
    {
        public static UnityModManager.ModEntry.ModLogger Logger;
        private static bool _explorerStarted;

        // Точка входа UMM
        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            Logger = modEntry.Logger;
            modEntry.OnToggle = OnToggle;
            Logger.Log("UnityExplorerLoader готов. Включи мод (Ctrl+F10), чтобы запустить UnityExplorer.");
            return true;
        }

        // Запускаем UnityExplorer в момент, когда пользователь включает мод
        // тумблером в меню UMM — а не сразу при загрузке игры, чтобы
        // не тратить память, если инспектор сейчас не нужен.
        private static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            if (value && !_explorerStarted)
            {
                try
                {
                    UnityExplorer.ExplorerStandalone.CreateInstance();
                    _explorerStarted = true;
                    Logger.Log("UnityExplorer запущен.");
                }
                catch (Exception ex)
                {
                    Logger.LogException("Не удалось запустить UnityExplorer: ", ex);
                }
            }

            return true;
        }
    }
}
