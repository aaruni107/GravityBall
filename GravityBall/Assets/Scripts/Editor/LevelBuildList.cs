using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;

/// <summary>
/// Keeps every Assets/Scenes/Levels/Level_N scene in the build list, so new levels show up in the menu.
/// Only adds missing scenes; it never removes or re-enables one.
/// </summary>
public class LevelBuildList : AssetPostprocessor
{
    private const string LevelFolder = "Assets/Scenes/Levels";

    [InitializeOnLoadMethod]
    private static void OnEditorLoad()
    {
        EditorApplication.delayCall += AddMissingLevels;
    }

    private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
    {
        if (imported.Concat(moved).Any(path => path.StartsWith(LevelFolder) && path.EndsWith(".unity")))
        {
            EditorApplication.delayCall += AddMissingLevels;
        }
    }

    private static void AddMissingLevels()
    {
        List<EditorBuildSettingsScene> scenes = EditorBuildSettings.scenes.ToList();

        List<string> missing = Directory.GetFiles(LevelFolder, "Level_*.unity")
            .Select(path => path.Replace('\\', '/'))
            .Where(path => int.TryParse(Path.GetFileNameWithoutExtension(path).Substring("Level_".Length), out _))
            .Where(path => scenes.All(scene => scene.path != path))
            .OrderBy(path => int.Parse(Path.GetFileNameWithoutExtension(path).Substring("Level_".Length)))
            .ToList();

        if (missing.Count == 0)
            return;

        scenes.AddRange(missing.Select(path => new EditorBuildSettingsScene(path, true)));
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
