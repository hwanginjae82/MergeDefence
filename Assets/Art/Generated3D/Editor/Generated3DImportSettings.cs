using UnityEditor;

namespace MergeDefence.Generated3D.Editor
{
    public sealed class Generated3DImportSettings
    {
        const string Prefix = "MergeDefence.Generated3D.ComfyImporter.";

        public string sourceFolder = @"A:\AI\ComfyUI_windows_portable\ComfyUI\output\3D";
        public string destinationFolder = "Assets/Art/Generated3D";
        public string prefabFolder = "Assets/Art/Generated3D/Prefabs";
        public float defaultScale = 1f;
        public bool createColliders;
        public bool overwriteExisting;
        public bool watchSourceFolder;

        public static Generated3DImportSettings Load()
        {
            var settings = new Generated3DImportSettings();
            settings.sourceFolder = EditorPrefs.GetString(Prefix + nameof(sourceFolder), settings.sourceFolder);
            settings.destinationFolder = EditorPrefs.GetString(Prefix + nameof(destinationFolder), settings.destinationFolder);
            settings.prefabFolder = EditorPrefs.GetString(Prefix + nameof(prefabFolder), settings.prefabFolder);
            settings.defaultScale = EditorPrefs.GetFloat(Prefix + nameof(defaultScale), settings.defaultScale);
            settings.createColliders = EditorPrefs.GetBool(Prefix + nameof(createColliders), settings.createColliders);
            settings.overwriteExisting = EditorPrefs.GetBool(Prefix + nameof(overwriteExisting), settings.overwriteExisting);
            settings.watchSourceFolder = EditorPrefs.GetBool(Prefix + nameof(watchSourceFolder), settings.watchSourceFolder);
            return settings;
        }

        public void Save()
        {
            EditorPrefs.SetString(Prefix + nameof(sourceFolder), sourceFolder);
            EditorPrefs.SetString(Prefix + nameof(destinationFolder), destinationFolder);
            EditorPrefs.SetString(Prefix + nameof(prefabFolder), prefabFolder);
            EditorPrefs.SetFloat(Prefix + nameof(defaultScale), defaultScale);
            EditorPrefs.SetBool(Prefix + nameof(createColliders), createColliders);
            EditorPrefs.SetBool(Prefix + nameof(overwriteExisting), overwriteExisting);
            EditorPrefs.SetBool(Prefix + nameof(watchSourceFolder), watchSourceFolder);
        }
    }
}
