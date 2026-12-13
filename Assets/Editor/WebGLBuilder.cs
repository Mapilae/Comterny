using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// GitHub Pages용 WebGL 빌드.
/// 배치모드: Unity.exe -batchmode -quit -projectPath . -buildTarget WebGL
///           -executeMethod WebGLBuilder.Build -webglOut &lt;출력 폴더&gt;
/// GitHub Pages는 Content-Encoding 헤더를 붙여 주지 않으므로
/// Gzip + Decompression Fallback(브라우저 JS로 압축 해제)으로 빌드한다.
/// </summary>
public static class WebGLBuilder
{
    [MenuItem("Tools/Build WebGL (GitHub Pages)")]
    public static void BuildFromMenu()
    {
        string path = EditorUtility.SaveFolderPanel("WebGL 출력 폴더", "", "WebGLBuild");
        if (!string.IsNullOrEmpty(path)) Run(path);
    }

    public static void Build()
    {
        string[] args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, "-webglOut");
        string outDir = (i >= 0 && i + 1 < args.Length) ? args[i + 1] : "Builds/WebGL";

        bool ok = Run(outDir);
        if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
    }

    static bool Run(string outDir)
    {
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;

        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outDir,
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log($"[WebGLBuilder] {report.summary.result}, {report.summary.totalSize / (1024 * 1024)} MB, {report.summary.totalErrors} errors -> {outDir}");
        return report.summary.result == BuildResult.Succeeded;
    }
}
