using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace MergeDefence.Generated3D.Editor
{
    public readonly struct Generated3DSourceFile
    {
        public readonly string FullPath;
        public readonly string Name;
        public readonly DateTime LastWriteTime;
        public readonly long Length;

        public Generated3DSourceFile(FileInfo file)
        {
            FullPath = file.FullName;
            Name = file.Name;
            LastWriteTime = file.LastWriteTime;
            Length = file.Length;
        }
    }

    public sealed class Generated3DImportResult
    {
        public bool success;
        public string message;
        public string copiedAssetPath;
        public string prefabAssetPath;
        public GameObject prefab;
    }

    public static class Generated3DImportPipeline
    {
        public const string GltfFastPackageName = "com.unity.cloud.gltfast";
        const int FileReadyAttempts = 8;
        const int FileReadyDelayMs = 250;
        const string BlenderPath = @"C:\Program Files\Blender Foundation\Blender 5.1\blender.exe";
        const string BlenderConvertScript = @"A:\MergeDefence\Tools\convert_glb_to_fbx_external_textures.py";

        public static bool IsGltfFastInstalled()
        {
            var projectRoot = GetProjectRoot();
            var manifestPath = Path.Combine(projectRoot, "Packages", "manifest.json");
            if (File.Exists(manifestPath) && File.ReadAllText(manifestPath).Contains(GltfFastPackageName))
                return true;

            var packageCachePath = Path.Combine(projectRoot, "Library", "PackageCache");
            if (!Directory.Exists(packageCachePath))
                return false;

            return Directory.GetDirectories(packageCachePath, GltfFastPackageName + "*").Length > 0;
        }

        public static List<Generated3DSourceFile> ScanSourceFolder(string sourceFolder)
        {
            if (string.IsNullOrWhiteSpace(sourceFolder) || !Directory.Exists(sourceFolder))
                return new List<Generated3DSourceFile>();

            return Directory.GetFiles(sourceFolder, "*.glb", SearchOption.TopDirectoryOnly)
                .Select(path => new Generated3DSourceFile(new FileInfo(path)))
                .OrderByDescending(file => file.LastWriteTime)
                .ToList();
        }

        public static Generated3DSourceFile? FindLatestGlb(string sourceFolder)
        {
            var files = ScanSourceFolder(sourceFolder);
            return files.Count == 0 ? null : files[0];
        }

        public static string GetDestinationAssetPath(string sourceFileName, string destinationFolder, bool overwriteExisting, Func<string, bool> assetPathExists)
        {
            var normalizedFolder = NormalizeAssetFolder(destinationFolder);
            var extension = Path.GetExtension(sourceFileName);
            var baseName = Path.GetFileNameWithoutExtension(sourceFileName);
            var candidate = CombineAssetPath(normalizedFolder, baseName + extension);

            if (overwriteExisting || !assetPathExists(candidate))
                return candidate;

            for (var index = 1; index < 10000; index++)
            {
                candidate = CombineAssetPath(normalizedFolder, $"{baseName}_{index:000}{extension}");
                if (!assetPathExists(candidate))
                    return candidate;
            }

            throw new IOException($"Could not find an available file name for {sourceFileName} in {normalizedFolder}.");
        }

        public static Generated3DImportResult CopyGlbToUnity(string sourceFullPath, Generated3DImportSettings settings)
        {
            var result = new Generated3DImportResult();
            if (!File.Exists(sourceFullPath))
                return Fail(result, $"Source GLB not found: {sourceFullPath}");

            if (!WaitForFileReady(sourceFullPath, out var readyError))
                return Fail(result, $"Source GLB is still busy: {readyError}");

            var destinationFolder = NormalizeAssetFolder(settings.destinationFolder);
            EnsureAssetFolder(destinationFolder);

            var destinationAssetPath = GetDestinationAssetPath(
                Path.GetFileName(sourceFullPath),
                destinationFolder,
                settings.overwriteExisting,
                AssetPathExists);

            var destinationFullPath = AssetPathToFullPath(destinationAssetPath);
            Directory.CreateDirectory(Path.GetDirectoryName(destinationFullPath));
            File.Copy(sourceFullPath, destinationFullPath, settings.overwriteExisting);
            AssetDatabase.ImportAsset(destinationAssetPath, ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            result.success = true;
            result.copiedAssetPath = destinationAssetPath;
            result.message = $"Copied GLB to {destinationAssetPath}";
            return result;
        }

        public static Generated3DImportResult ConvertSourceToFbxPrefab(string sourceFullPath, Generated3DImportSettings settings, bool placeInScene)
        {
            var result = new Generated3DImportResult();
            if (!File.Exists(sourceFullPath))
                return Fail(result, $"Source GLB not found: {sourceFullPath}");

            if (!File.Exists(BlenderPath))
                return Fail(result, $"Blender not found: {BlenderPath}");

            if (!File.Exists(BlenderConvertScript))
                return Fail(result, $"Blender conversion script not found: {BlenderConvertScript}");

            if (!WaitForFileReady(sourceFullPath, out var readyError))
                return Fail(result, $"Source GLB is still busy: {readyError}");

            var baseName = Path.GetFileNameWithoutExtension(sourceFullPath);
            var destinationRoot = NormalizeAssetFolder(settings.destinationFolder);
            var sourceAssetFolder = CombineAssetPath(destinationRoot, "SourceGLB");
            var modelAssetFolder = CombineAssetPath(destinationRoot, "Models");
            var textureAssetFolder = CombineAssetPath(CombineAssetPath(destinationRoot, "Textures"), baseName);
            var materialAssetFolder = CombineAssetPath(destinationRoot, "Materials");
            var prefabAssetFolder = NormalizeAssetFolder(settings.prefabFolder);

            EnsureAssetFolder(sourceAssetFolder);
            EnsureAssetFolder(modelAssetFolder);
            EnsureAssetFolder(textureAssetFolder);
            EnsureAssetFolder(materialAssetFolder);
            EnsureAssetFolder(prefabAssetFolder);

            var sourceAssetPath = CombineAssetPath(sourceAssetFolder, baseName + ".glb");
            File.Copy(sourceFullPath, AssetPathToFullPath(sourceAssetPath), true);

            var fbxAssetPath = CombineAssetPath(modelAssetFolder, baseName + ".fbx");
            var fbxFullPath = AssetPathToFullPath(fbxAssetPath);
            var textureFullFolder = AssetPathToFullPath(textureAssetFolder);

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = BlenderPath,
                    Arguments = $"--background --python \"{BlenderConvertScript}\" -- \"{AssetPathToFullPath(sourceAssetPath)}\" \"{fbxFullPath}\" \"{textureFullFolder}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                }
            };

            process.Start();
            var stdout = process.StandardOutput.ReadToEnd();
            var stderr = process.StandardError.ReadToEnd();
            process.WaitForExit();
            Debug.Log(stdout);
            if (!string.IsNullOrWhiteSpace(stderr))
                Debug.LogWarning(stderr);

            if (process.ExitCode != 0)
                return Fail(result, $"Blender conversion failed with exit code {process.ExitCode}: {stderr}");

            AssetDatabase.ImportAsset(sourceAssetPath, ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.ImportAsset(fbxAssetPath, ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            var textureAssetPath = Directory.GetFiles(textureFullFolder, "*.png", SearchOption.TopDirectoryOnly)
                .Select(FullPathToAssetPath)
                .FirstOrDefault();
            if (string.IsNullOrEmpty(textureAssetPath))
                return Fail(result, $"FBX was created but no texture PNG was exported under {textureAssetFolder}.");

            AssetDatabase.ImportAsset(textureAssetPath, ImportAssetOptions.ForceSynchronousImport);
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(textureAssetPath);
            var materialAssetPath = CombineAssetPath(materialAssetFolder, baseName + ".mat");
            var material = AssetDatabase.LoadAssetAtPath<Material>(materialAssetPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                AssetDatabase.CreateAsset(material, materialAssetPath);
            }

            material.mainTexture = texture;
            material.SetTexture("_BaseMap", texture);
            material.SetColor("_BaseColor", Color.white);
            EditorUtility.SetDirty(material);

            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(fbxAssetPath);
            if (fbx == null)
                return Fail(result, $"FBX import failed: {fbxAssetPath}");

            var prefabAssetPath = CombineAssetPath(prefabAssetFolder, baseName + ".prefab");
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(fbx);
            if (instance == null)
                instance = UnityEngine.Object.Instantiate(fbx);

            try
            {
                instance.name = baseName;
                instance.transform.localScale = Vector3.one * Mathf.Max(0.0001f, settings.defaultScale);
                foreach (var renderer in instance.GetComponentsInChildren<Renderer>(true))
                    renderer.sharedMaterial = material;
                if (settings.createColliders)
                    AddMeshColliders(instance);

                var prefab = PrefabUtility.SaveAsPrefabAsset(instance, prefabAssetPath);
                if (prefab == null)
                    return Fail(result, $"Prefab save failed: {prefabAssetPath}");

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                result.success = true;
                result.copiedAssetPath = fbxAssetPath;
                result.prefabAssetPath = prefabAssetPath;
                result.prefab = prefab;
                result.message = $"Created FBX, material, and prefab: {prefabAssetPath}";
                if (placeInScene)
                    PlacePrefabInScene(prefabAssetPath);
                return result;
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(instance);
            }
        }

        public static Generated3DImportResult ImportGlbAsset(string glbAssetPath)
        {
            var result = new Generated3DImportResult { copiedAssetPath = glbAssetPath };
            if (!IsGltfFastInstalled())
                return Fail(result, $"glTFast package is not installed. Install {GltfFastPackageName} in Package Manager, then import again.");

            AssetDatabase.ImportAsset(glbAssetPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            var imported = AssetDatabase.LoadAssetAtPath<GameObject>(glbAssetPath);
            if (imported == null)
                return Fail(result, $"GLB import failed or did not produce a GameObject: {glbAssetPath}");

            result.success = true;
            result.message = $"Imported GLB asset: {glbAssetPath}";
            return result;
        }

        public static Generated3DImportResult CreatePrefabFromImportedGlb(string glbAssetPath, Generated3DImportSettings settings)
        {
            var result = new Generated3DImportResult { copiedAssetPath = glbAssetPath };
            var imported = AssetDatabase.LoadAssetAtPath<GameObject>(glbAssetPath);
            if (imported == null)
                return Fail(result, $"Cannot create prefab because no imported GameObject exists at {glbAssetPath}.");

            var prefabFolder = NormalizeAssetFolder(settings.prefabFolder);
            EnsureAssetFolder(prefabFolder);

            var prefabName = Path.GetFileNameWithoutExtension(glbAssetPath);
            var prefabPath = CombineAssetPath(prefabFolder, prefabName + ".prefab");
            if (!settings.overwriteExisting)
                prefabPath = AssetDatabase.GenerateUniqueAssetPath(prefabPath);

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(imported);
            if (instance == null)
                instance = UnityEngine.Object.Instantiate(imported);

            try
            {
                instance.name = prefabName;
                instance.transform.localScale = Vector3.one * Mathf.Max(0.0001f, settings.defaultScale);

                if (settings.createColliders)
                    AddMeshColliders(instance);

                var prefab = PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
                if (prefab == null)
                    return Fail(result, $"Prefab save failed: {prefabPath}");

                result.success = true;
                result.prefab = prefab;
                result.prefabAssetPath = prefabPath;
                result.message = $"Created prefab: {prefabPath}";
                return result;
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(instance);
            }
        }

        public static Generated3DImportResult ImportSourceToPrefab(string sourceFullPath, Generated3DImportSettings settings, bool placeInScene)
        {
            var copy = CopyGlbToUnity(sourceFullPath, settings);
            if (!copy.success)
                return copy;

            var import = ImportGlbAsset(copy.copiedAssetPath);
            if (!import.success)
                return import;

            var prefab = CreatePrefabFromImportedGlb(copy.copiedAssetPath, settings);
            if (!prefab.success)
                return prefab;

            if (placeInScene)
                PlacePrefabInScene(prefab.prefabAssetPath);

            return prefab;
        }

        public static GameObject PlacePrefabInScene(string prefabAssetPath)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabAssetPath);
            if (prefab == null)
                throw new InvalidOperationException($"Prefab not found: {prefabAssetPath}");

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            if (instance == null)
                instance = UnityEngine.Object.Instantiate(prefab);

            Undo.RegisterCreatedObjectUndo(instance, "Place Generated 3D Prefab");
            Selection.activeGameObject = instance;
            EditorGUIUtility.PingObject(instance);
            return instance;
        }

        static void AddMeshColliders(GameObject root)
        {
            foreach (var meshFilter in root.GetComponentsInChildren<MeshFilter>(true))
            {
                if (meshFilter.sharedMesh == null)
                    continue;

                var collider = meshFilter.GetComponent<MeshCollider>();
                if (collider == null)
                    collider = meshFilter.gameObject.AddComponent<MeshCollider>();

                collider.sharedMesh = meshFilter.sharedMesh;
            }
        }

        static bool WaitForFileReady(string path, out string error)
        {
            error = null;
            for (var attempt = 0; attempt < FileReadyAttempts; attempt++)
            {
                try
                {
                    using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                        return true;
                }
                catch (IOException ex)
                {
                    error = ex.Message;
                    Thread.Sleep(FileReadyDelayMs);
                }
                catch (UnauthorizedAccessException ex)
                {
                    error = ex.Message;
                    Thread.Sleep(FileReadyDelayMs);
                }
            }

            return false;
        }

        static Generated3DImportResult Fail(Generated3DImportResult result, string message)
        {
            result.success = false;
            result.message = message;
            return result;
        }

        static bool AssetPathExists(string assetPath)
        {
            var fullPath = AssetPathToFullPath(assetPath);
            return File.Exists(fullPath) || Directory.Exists(fullPath) || AssetDatabase.LoadMainAssetAtPath(assetPath) != null;
        }

        static string NormalizeAssetFolder(string assetFolder)
        {
            var normalized = string.IsNullOrWhiteSpace(assetFolder) ? "Assets" : assetFolder.Replace('\\', '/').TrimEnd('/');
            if (!normalized.StartsWith("Assets", StringComparison.Ordinal))
                throw new ArgumentException($"Unity asset folder must start with Assets: {assetFolder}");
            return normalized;
        }

        static string CombineAssetPath(string folder, string fileName)
        {
            return folder.TrimEnd('/') + "/" + fileName;
        }

        static void EnsureAssetFolder(string assetFolder)
        {
            var normalized = NormalizeAssetFolder(assetFolder);
            var fullPath = AssetPathToFullPath(normalized);
            if (!Directory.Exists(fullPath))
            {
                Directory.CreateDirectory(fullPath);
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            }
        }

        static string FullPathToAssetPath(string fullPath)
        {
            var projectRoot = GetProjectRoot().Replace('\\', '/');
            var normalized = fullPath.Replace('\\', '/');
            if (!normalized.StartsWith(projectRoot, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"Path is outside project: {fullPath}");
            return normalized.Substring(projectRoot.Length + 1);
        }

        static string AssetPathToFullPath(string assetPath)
        {
            var relative = assetPath.Replace('/', Path.DirectorySeparatorChar);
            return Path.Combine(GetProjectRoot(), relative);
        }

        static string GetProjectRoot()
        {
            return Directory.GetParent(Application.dataPath).FullName;
        }
    }
}
