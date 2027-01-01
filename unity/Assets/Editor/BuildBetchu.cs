using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildBetchu
{
    [MenuItem("BETCHU/Build Windows")]
    public static void BuildWindows()
    {
        const BuildTarget target = BuildTarget.StandaloneWindows64;
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, target))
            throw new BuildFailedException("Install Windows Build Support for this editor in Unity Hub.");

        string output = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds", "Windows"));
        Directory.CreateDirectory(output);
        var options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/Main.unity" },
            target = target,
            locationPathName = Path.Combine(output, "Betchu.exe"),
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report == null || report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException("BETCHU Windows build failed. See the preceding Unity log entries.");
        Debug.Log("Built BETCHU at " + report.summary.outputPath);
    }
}

// IMGUI draws the artwork directly as textures, including the transparent egg overlays.
internal sealed class BetchuTextureImporter : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Resources/", StringComparison.Ordinal) ||
            !assetPath.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
            return;

        var texture = (TextureImporter)assetImporter;
        texture.textureType = TextureImporterType.Default;
        texture.alphaSource = TextureImporterAlphaSource.FromInput;
        texture.alphaIsTransparency = true;
        texture.isReadable = Betchu.UnityBetchu.HasTranslucentAccents(Path.GetFileNameWithoutExtension(assetPath));
        texture.sRGBTexture = true;
        texture.npotScale = TextureImporterNPOTScale.None;
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.mipmapEnabled = true;
        texture.filterMode = FilterMode.Trilinear;
        texture.textureCompression = TextureImporterCompression.Uncompressed;
    }
}
