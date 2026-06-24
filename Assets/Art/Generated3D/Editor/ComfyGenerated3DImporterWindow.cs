using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MergeDefence.Generated3D.Editor
{
    public sealed class ComfyGenerated3DImporterWindow : EditorWindow
    {
        readonly List<Generated3DSourceFile> scannedFiles = new List<Generated3DSourceFile>();
        readonly List<string> logs = new List<string>();
        readonly Queue<string> pendingWatcherImports = new Queue<string>();

        Generated3DImportSettings settings;
        FileSystemWatcher watcher;
        Vector2 fileScroll;
        Vector2 logScroll;

        [MenuItem("Tools/Generated 3D/ComfyUI Importer")]
        public static void Open()
        {
            GetWindow<ComfyGenerated3DImporterWindow>("ComfyUI 3D Importer");
        }

        void OnEnable()
        {
            settings = Generated3DImportSettings.Load();
            EditorApplication.update += OnEditorUpdate;
            if (settings.watchSourceFolder)
                StartWatcher();
        }

        void OnDisable()
        {
            StopWatcher();
            EditorApplication.update -= OnEditorUpdate;
            settings.Save();
        }

        void OnGUI()
        {
            DrawSettings();
            EditorGUILayout.Space(8f);
            DrawActions();
            EditorGUILayout.Space(8f);
            DrawPackageAndFolderStatus();
            EditorGUILayout.Space(8f);
            DrawFileList();
            EditorGUILayout.Space(8f);
            DrawLogs();
        }

        void DrawSettings()
        {
            EditorGUILayout.LabelField("ComfyUI Generated 3D", EditorStyles.boldLabel);

            EditorGUI.BeginChangeCheck();
            settings.sourceFolder = DrawFolderField("ComfyUI Source Folder", settings.sourceFolder, false);
            settings.destinationFolder = DrawFolderField("Unity Destination Folder", settings.destinationFolder, true);
            settings.prefabFolder = DrawFolderField("Prefab Folder", settings.prefabFolder, true);
            settings.defaultScale = EditorGUILayout.FloatField("Default Scale", settings.defaultScale);
            settings.createColliders = EditorGUILayout.Toggle("Create MeshColliders", settings.createColliders);
            settings.overwriteExisting = EditorGUILayout.Toggle("Overwrite Existing Files", settings.overwriteExisting);
            var watch = EditorGUILayout.Toggle("Watch Source Folder", settings.watchSourceFolder);
            if (EditorGUI.EndChangeCheck())
            {
                settings.defaultScale = Mathf.Max(0.0001f, settings.defaultScale);
                if (watch != settings.watchSourceFolder)
                {
                    settings.watchSourceFolder = watch;
                    if (settings.watchSourceFolder)
                        StartWatcher();
                    else
                        StopWatcher();
                }

                settings.Save();
            }
        }

        string DrawFolderField(string label, string value, bool unityAssetFolder)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                value = EditorGUILayout.TextField(label, value);
                if (GUILayout.Button("...", GUILayout.Width(32f)))
                {
                    var start = unityAssetFolder ? Application.dataPath : value;
                    var selected = EditorUtility.OpenFolderPanel(label, start, string.Empty);
                    if (!string.IsNullOrEmpty(selected))
                        value = unityAssetFolder ? ToAssetPathIfPossible(selected) : selected;
                }
            }

            return value;
        }

        void DrawActions()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("폴더 스캔"))
                    ScanFolder();

                if (GUILayout.Button("최신 파일 자동 Import"))
                    ImportLatest(false);

                if (GUILayout.Button("최신 파일 Import 후 Scene 배치"))
                    ImportLatest(true);

                if (GUILayout.Button("최신 파일 FBX+Prefab 생성"))
                    ConvertLatestToFbxPrefab(false);
            }
        }

        void DrawPackageAndFolderStatus()
        {
            if (!Generated3DImportPipeline.IsGltfFastInstalled())
            {
                EditorGUILayout.HelpBox(
                    $"glTFast package is not installed. Install {Generated3DImportPipeline.GltfFastPackageName} in Package Manager before importing GLB assets.",
                    MessageType.Warning);
            }

            if (!Directory.Exists(settings.sourceFolder))
                EditorGUILayout.HelpBox($"Source Folder does not exist: {settings.sourceFolder}", MessageType.Error);
        }

        void DrawFileList()
        {
            EditorGUILayout.LabelField($"GLB Files ({scannedFiles.Count})", EditorStyles.boldLabel);
            fileScroll = EditorGUILayout.BeginScrollView(fileScroll, GUILayout.MinHeight(180f));

            foreach (var file in scannedFiles)
            {
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    EditorGUILayout.LabelField(file.Name, EditorStyles.boldLabel);
                    EditorGUILayout.LabelField($"Modified: {file.LastWriteTime:yyyy-MM-dd HH:mm:ss}    Size: {FormatBytes(file.Length)}");

                    using (new EditorGUILayout.HorizontalScope())
                    {
                        if (GUILayout.Button("Unity로 복사"))
                            RunAndLog(() => Generated3DImportPipeline.CopyGlbToUnity(file.FullPath, settings));

                        if (GUILayout.Button("Import 실행"))
                            CopyThenImport(file.FullPath);

                        if (GUILayout.Button("Prefab 생성"))
                            RunAndLog(() => Generated3DImportPipeline.ImportSourceToPrefab(file.FullPath, settings, false));

                        if (GUILayout.Button("FBX+Prefab 생성"))
                            RunAndLog(() => Generated3DImportPipeline.ConvertSourceToFbxPrefab(file.FullPath, settings, false));

                        if (GUILayout.Button("Scene에 배치"))
                            RunAndLog(() => Generated3DImportPipeline.ConvertSourceToFbxPrefab(file.FullPath, settings, true));

                        if (GUILayout.Button("원본 폴더 열기"))
                            EditorUtility.RevealInFinder(file.FullPath);
                    }
                }
            }

            EditorGUILayout.EndScrollView();
        }

        void DrawLogs()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField("Result Log", EditorStyles.boldLabel);
                if (GUILayout.Button("Clear", GUILayout.Width(64f)))
                    logs.Clear();
            }

            logScroll = EditorGUILayout.BeginScrollView(logScroll, GUILayout.MinHeight(120f));
            foreach (var line in logs)
                EditorGUILayout.LabelField(line, EditorStyles.wordWrappedLabel);
            EditorGUILayout.EndScrollView();
        }

        void ScanFolder()
        {
            scannedFiles.Clear();
            if (!Directory.Exists(settings.sourceFolder))
            {
                LogError($"Source Folder does not exist: {settings.sourceFolder}");
                return;
            }

            scannedFiles.AddRange(Generated3DImportPipeline.ScanSourceFolder(settings.sourceFolder));
            Log($"Scanned {scannedFiles.Count} GLB file(s).");
        }

        void ImportLatest(bool placeInScene)
        {
            var latest = Generated3DImportPipeline.FindLatestGlb(settings.sourceFolder);
            if (!latest.HasValue)
            {
                LogError($"No GLB files found in {settings.sourceFolder}");
                return;
            }

            RunAndLog(() => Generated3DImportPipeline.ImportSourceToPrefab(latest.Value.FullPath, settings, placeInScene));
            ScanFolder();
        }


        void ConvertLatestToFbxPrefab(bool placeInScene)
        {
            var latest = Generated3DImportPipeline.FindLatestGlb(settings.sourceFolder);
            if (!latest.HasValue)
            {
                LogError($"No GLB files found in {settings.sourceFolder}");
                return;
            }

            RunAndLog(() => Generated3DImportPipeline.ConvertSourceToFbxPrefab(latest.Value.FullPath, settings, placeInScene));
            ScanFolder();
        }
        void CopyThenImport(string sourceFullPath)
        {
            var copy = Generated3DImportPipeline.CopyGlbToUnity(sourceFullPath, settings);
            LogResult(copy);
            if (copy.success)
                RunAndLog(() => Generated3DImportPipeline.ImportGlbAsset(copy.copiedAssetPath));
        }

        void RunAndLog(Func<Generated3DImportResult> action)
        {
            try
            {
                LogResult(action());
            }
            catch (Exception ex)
            {
                LogError(ex.Message);
            }
        }

        void LogResult(Generated3DImportResult result)
        {
            if (result.success)
                Log(result.message);
            else
                LogError(result.message);
        }

        void StartWatcher()
        {
            StopWatcher();
            if (!Directory.Exists(settings.sourceFolder))
            {
                LogError($"Cannot start watcher. Source Folder does not exist: {settings.sourceFolder}");
                settings.watchSourceFolder = false;
                settings.Save();
                return;
            }

            watcher = new FileSystemWatcher(settings.sourceFolder, "*.glb");
            watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size;
            watcher.Created += OnWatcherEvent;
            watcher.Changed += OnWatcherEvent;
            watcher.Renamed += OnWatcherRenamed;
            watcher.EnableRaisingEvents = true;
            Log($"Watching {settings.sourceFolder}");
        }

        void StopWatcher()
        {
            if (watcher == null)
                return;

            watcher.EnableRaisingEvents = false;
            watcher.Created -= OnWatcherEvent;
            watcher.Changed -= OnWatcherEvent;
            watcher.Renamed -= OnWatcherRenamed;
            watcher.Dispose();
            watcher = null;
        }

        void OnWatcherEvent(object sender, FileSystemEventArgs args)
        {
            lock (pendingWatcherImports)
                pendingWatcherImports.Enqueue(args.FullPath);
        }

        void OnWatcherRenamed(object sender, RenamedEventArgs args)
        {
            lock (pendingWatcherImports)
                pendingWatcherImports.Enqueue(args.FullPath);
        }

        void OnEditorUpdate()
        {
            if (pendingWatcherImports.Count == 0)
                return;

            string path = null;
            lock (pendingWatcherImports)
            {
                if (pendingWatcherImports.Count > 0)
                    path = pendingWatcherImports.Dequeue();
            }

            if (string.IsNullOrEmpty(path) || !File.Exists(path))
                return;

            RunAndLog(() => Generated3DImportPipeline.ImportSourceToPrefab(path, settings, false));
            ScanFolder();
            Repaint();
        }

        void Log(string message)
        {
            var line = $"[{DateTime.Now:HH:mm:ss}] {message}";
            logs.Insert(0, line);
            Debug.Log("[ComfyUI 3D Importer] " + message);
        }

        void LogError(string message)
        {
            var line = $"[{DateTime.Now:HH:mm:ss}] ERROR: {message}";
            logs.Insert(0, line);
            Debug.LogError("[ComfyUI 3D Importer] " + message);
        }

        static string ToAssetPathIfPossible(string absolutePath)
        {
            var projectRoot = Directory.GetParent(Application.dataPath).FullName.Replace('\\', '/');
            var normalized = absolutePath.Replace('\\', '/');
            if (normalized.StartsWith(projectRoot, StringComparison.OrdinalIgnoreCase))
                return normalized.Substring(projectRoot.Length + 1);
            return absolutePath;
        }

        static string FormatBytes(long bytes)
        {
            if (bytes >= 1024 * 1024)
                return $"{bytes / (1024f * 1024f):0.0} MB";
            if (bytes >= 1024)
                return $"{bytes / 1024f:0.0} KB";
            return bytes + " B";
        }
    }
}


