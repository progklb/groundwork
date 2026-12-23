using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>
    /// Values to tune, with one asset per project at <c>Resources/Settings/&lt;TypeName&gt;</c>. Read them through
    /// <see cref="Instance"/> every time instead of keeping a copy, and changes in the Inspector show at once, also in play mode.
    /// Without an asset it uses the default values and says so once.
    /// Tools > Groundwork > Create Missing Settings makes the assets.
    /// </summary>
    public abstract class SettingsAsset<T> : ScriptableObject where T : SettingsAsset<T>
    {
        /// <summary>The folder inside Resources that every settings asset lives in.</summary>
        public const string Folder = "Settings";

        private static T _instance;

        public static T Instance
        {
            get
            {
                if (_instance != null) return _instance;
                string path = Folder + "/" + typeof(T).Name;
                _instance = Resources.Load<T>(path);
                if (_instance != null) return _instance;

                Debug.LogWarning($"There is no asset at Resources/{path}, so {typeof(T).Name} uses its default values. Tools > Groundwork > Create Missing Settings makes one.");
                _instance = CreateInstance<T>();
                _instance.hideFlags = HideFlags.HideAndDontSave;
                return _instance;
            }
        }
    }
}
