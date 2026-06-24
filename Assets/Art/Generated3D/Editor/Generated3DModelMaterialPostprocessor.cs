using System.IO;
using UnityEditor;
using UnityEngine;

namespace MergeDefence.Generated3D.Editor
{
    public sealed class Generated3DModelMaterialPostprocessor : AssetPostprocessor
    {
        const string ModelFolder = "Assets/Art/Generated3D/Models/";
        const string TextureRoot = "Assets/Art/Generated3D/Textures/";
        const string MaterialRoot = "Assets/Art/Generated3D/Materials/";

        Material OnAssignMaterialModel(Material sourceMaterial, Renderer renderer)
        {
            if (!assetPath.StartsWith(ModelFolder) || !assetPath.EndsWith(".fbx"))
                return null;

            var baseName = Path.GetFileNameWithoutExtension(assetPath);
            var material = GetOrCreateGeneratedMaterial(baseName);
            return material != null ? material : null;
        }

        static Material GetOrCreateGeneratedMaterial(string baseName)
        {
            var texturePath = $"{TextureRoot}{baseName}/Image_0.png";
            var materialPath = $"{MaterialRoot}{baseName}.mat";
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            if (texture == null)
                return null;

            EnsureFolder(MaterialRoot.TrimEnd('/'));

            var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                AssetDatabase.CreateAsset(material, materialPath);
            }

            material.mainTexture = texture;
            if (material.HasProperty("_BaseMap"))
                material.SetTexture("_BaseMap", texture);
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", Color.white);

            EditorUtility.SetDirty(material);
            return material;
        }

        [MenuItem("Tools/Generated 3D/Reimport Models And Fix Materials")]
        public static void ReimportModelsAndFixMaterials()
        {
            EnsureFolder(MaterialRoot.TrimEnd('/'));

            var modelGuids = AssetDatabase.FindAssets("t:Model", new[] { ModelFolder.TrimEnd('/') });
            foreach (var guid in modelGuids)
            {
                var modelPath = AssetDatabase.GUIDToAssetPath(guid);
                var baseName = Path.GetFileNameWithoutExtension(modelPath);
                GetOrCreateGeneratedMaterial(baseName);
                AssetDatabase.ImportAsset(modelPath, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"Generated 3D material remap complete. Reimported {modelGuids.Length} model(s).");
        }

        static void EnsureFolder(string assetFolder)
        {
            var projectRoot = Directory.GetParent(Application.dataPath).FullName;
            var fullPath = Path.Combine(projectRoot, assetFolder.Replace('/', Path.DirectorySeparatorChar));
            if (!Directory.Exists(fullPath))
                Directory.CreateDirectory(fullPath);
        }
    }
}
