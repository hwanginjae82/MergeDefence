using System.IO;
using UnityEditor;
using UnityEngine;

namespace MergeDefence.Generated3D.Editor
{
    public static class Generated3DMaterialFixer
    {
        const string FireFbxPath = "Assets/Art/Generated3D/Models/kingdom_cannon_06_fire.fbx";
        const string FireTexturePath = "Assets/Art/Generated3D/Textures/kingdom_cannon_06_fire/Image_0.png";
        const string FireMaterialPath = "Assets/Art/Generated3D/Materials/kingdom_cannon_06_fire.mat";
        const string FirePrefabPath = "Assets/Art/Generated3D/Prefabs/kingdom_cannon_06_fire.prefab";

        [MenuItem("Tools/Generated 3D/Fix Fire Cannon Material")]
        public static void FixFireCannonMaterial()
        {
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(FireFbxPath);
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(FireTexturePath);

            if (source == null)
            {
                Debug.LogError($"Generated 3D material fix failed. Missing FBX: {FireFbxPath}");
                return;
            }

            if (texture == null)
            {
                Debug.LogError($"Generated 3D material fix failed. Missing texture: {FireTexturePath}");
                return;
            }

            EnsureFolder("Assets/Art/Generated3D/Materials");
            EnsureFolder("Assets/Art/Generated3D/Prefabs");

            var material = AssetDatabase.LoadAssetAtPath<Material>(FireMaterialPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                AssetDatabase.CreateAsset(material, FireMaterialPath);
            }

            material.mainTexture = texture;
            material.SetTexture("_BaseMap", texture);
            material.SetColor("_BaseColor", Color.white);
            EditorUtility.SetDirty(material);

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
            if (instance == null)
                instance = Object.Instantiate(source);

            try
            {
                instance.name = "kingdom_cannon_06_fire";
                foreach (var renderer in instance.GetComponentsInChildren<Renderer>(true))
                    renderer.sharedMaterial = material;

                PrefabUtility.SaveAsPrefabAsset(instance, FirePrefabPath);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log($"Generated 3D material fix complete: {FirePrefabPath}");
            }
            finally
            {
                Object.DestroyImmediate(instance);
            }
        }

        static void EnsureFolder(string assetFolder)
        {
            var fullPath = Path.Combine(Directory.GetParent(Application.dataPath).FullName, assetFolder);
            if (!Directory.Exists(fullPath))
                Directory.CreateDirectory(fullPath);
        }
    }
}
