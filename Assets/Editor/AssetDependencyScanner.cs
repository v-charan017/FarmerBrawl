using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class AssetDependencyScanner : EditorWindow
{
    [MenuItem("Tools/Asset Dependency Scanner")]
    static void Open()
    {
        GetWindow<AssetDependencyScanner>("Asset Scanner");
    }

    void OnGUI()
    {
        GUILayout.Label("Unity Asset Dependency Scanner",
            EditorStyles.boldLabel);

        if (GUILayout.Button("Scan All Build Scenes"))
        {
            ScanScenes();
        }
    }

    void ScanScenes()
    {
        var required = new HashSet<string>();

        // Get scenes included in Build Settings
        var scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToList();

        foreach (string scene in scenes)
        {
            required.Add(scene);

            foreach (string dependency in
                AssetDatabase.GetDependencies(scene, true))
            {
                required.Add(dependency);
            }
        }

        string output = Path.Combine(
            Application.dataPath,
            "..", "RequiredAssets.txt"
        );

        File.WriteAllLines(output, required.OrderBy(x => x));

        long totalSize = 0;

        foreach (string asset in required)
        {
            if (File.Exists(asset))
                totalSize += new FileInfo(asset).Length;
        }

        Debug.Log("Scan complete!");
        Debug.Log("Required assets: " + required.Count);
        Debug.Log("Approximate size: " +
            (totalSize / (1024f * 1024f)).ToString("F2") + " MB");

        Debug.Log("Report saved at: " + output);


        string projectRoot = Directory.GetParent(Application.dataPath).FullName;

        Debug.Log("===== ASSET SIZE REPORT =====");

        foreach (string asset in required)
        {
            string fullPath = Path.Combine(projectRoot, asset);

            if (File.Exists(fullPath))
            {
                long size = new FileInfo(fullPath).Length;

                Debug.Log(
                    $"{size / 1024f:F2} KB | {size / (1024f * 1024f):F3} MB | {asset}"
                );
            }
        }
    }
}