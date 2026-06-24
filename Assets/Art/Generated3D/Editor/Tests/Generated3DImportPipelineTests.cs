using NUnit.Framework;

namespace MergeDefence.Generated3D.Editor.Tests
{
    public class Generated3DImportPipelineTests
    {
        [Test]
        public void GetDestinationAssetPath_OverwritesExistingFile_WhenOverwriteEnabled()
        {
            var result = Generated3DImportPipeline.GetDestinationAssetPath(
                "Hy3D_textured_00001_.glb",
                "Assets/Art/Generated3D",
                true,
                _ => true);

            Assert.AreEqual("Assets/Art/Generated3D/Hy3D_textured_00001_.glb", result);
        }

        [Test]
        public void GetDestinationAssetPath_AddsNumericSuffix_WhenOverwriteDisabledAndFileExists()
        {
            var result = Generated3DImportPipeline.GetDestinationAssetPath(
                "Hy3D_textured_00001_.glb",
                "Assets/Art/Generated3D",
                false,
                path => path == "Assets/Art/Generated3D/Hy3D_textured_00001_.glb"
                    || path == "Assets/Art/Generated3D/Hy3D_textured_00001__001.glb");

            Assert.AreEqual("Assets/Art/Generated3D/Hy3D_textured_00001__002.glb", result);
        }

        [Test]
        public void GetDestinationAssetPath_NormalizesBackslashesInAssetFolder()
        {
            var result = Generated3DImportPipeline.GetDestinationAssetPath(
                "Hy3D_00002_.glb",
                "Assets\\Art\\Generated3D",
                false,
                _ => false);

            Assert.AreEqual("Assets/Art/Generated3D/Hy3D_00002_.glb", result);
        }
    }
}
