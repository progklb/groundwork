using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Groundwork.Toolkit.Unity.Editor
{
    /// <summary>Makes an asset with the default values for every <see cref="SettingsAsset{T}"/> that doesn't have one yet.</summary>
    public static class SettingsCreator
    {
        private const string Folder = SettingsAsset<None>.Folder;

        [MenuItem("Tools/Groundwork/Create Missing Settings")]
        private static void CreateFromMenu()
        {
            var made = CreateMissing();
            Debug.Log(made.Count == 0 ? "Every settings asset already exists." : "Created " + string.Join(", ", made));
        }

        /// <summary>Returns the paths of the assets it made.</summary>
        public static List<string> CreateMissing()
        {
            var made = new List<string>();
            foreach (var type in TypeCache.GetTypesDerivedFrom<ScriptableObject>().Where(IsSettings).OrderBy(t => t.Name))
            {
                if (Resources.Load(Folder + "/" + type.Name, type) != null) continue;
                string path = $"{FindFolder()}/{type.Name}.asset";
                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance(type), path);
                made.Add(path);
            }
            AssetDatabase.SaveAssets();
            return made;
        }

        private static bool IsSettings(Type type)
        {
            if (type.IsAbstract || type.IsGenericType || type == typeof(None) || IsTestCode(type)) return false;
            for (var parent = type.BaseType; parent != null; parent = parent.BaseType)
                if (parent.IsGenericType && parent.GetGenericTypeDefinition() == typeof(SettingsAsset<>)) return true;
            return false;
        }

        private static bool IsTestCode(Type type)
            => type.Assembly.GetReferencedAssemblies().Any(a => a.Name.StartsWith("nunit", StringComparison.OrdinalIgnoreCase));

        /// <summary>The Resources/Settings folder that the project already has, or else a new one.</summary>
        private static string FindFolder()
        {
            var existing = Directory.GetDirectories("Assets", Folder, SearchOption.AllDirectories)
                .Select(d => d.Replace('\\', '/')).FirstOrDefault(d => d.EndsWith("/Resources/" + Folder));
            if (existing != null) return existing;
            const string path = "Assets/Resources/" + Folder;
            Directory.CreateDirectory(path);
            AssetDatabase.Refresh();
            return path;
        }

        /// <summary>Only here to read the name of the folder.</summary>
        private sealed class None : SettingsAsset<None> { }
    }
}
