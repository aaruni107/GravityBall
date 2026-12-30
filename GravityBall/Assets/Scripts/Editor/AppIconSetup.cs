using System.Linq;
using UnityEditor;
using UnityEditor.Build;
#if UNITY_ANDROID
using UnityEditor.Android;
#endif
using UnityEngine;

// Fills in the app icon in Player Settings when none is set. Icons you choose
// yourself are left alone.
[InitializeOnLoad]
public static class AppIconSetup
{
    private const string Folder = "Assets/UI/Image/AppIcon/";

    static AppIconSetup()
    {
        // Assets can't be loaded yet while scripts are still starting up
        EditorApplication.delayCall += FillInMissingIcons;
    }

    private static void FillInMissingIcons()
    {
        bool changed = false;
        Texture2D icon = Load("AppIcon");

        if (icon != null && PlayerSettings.GetIcons(NamedBuildTarget.Unknown, IconKind.Any).All(i => i == null))
        {
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            changed = true;
        }

#if UNITY_ANDROID
        changed |= FillIn(AndroidPlatformIconKind.Adaptive, Load("AppIconBackground"), Load("AppIconForeground"));
        changed |= FillIn(AndroidPlatformIconKind.Round, Load("AppIconRound"));
        changed |= FillIn(AndroidPlatformIconKind.Legacy, icon);
#endif

        if (changed)
        {
            AssetDatabase.SaveAssets();
            Debug.Log("App icon set in Player Settings.");
        }
    }

#if UNITY_ANDROID
    private static bool FillIn(PlatformIconKind kind, params Texture2D[] layers)
    {
        PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
        if (layers.Contains(null) || icons.Any(i => i.GetTextures().Any(t => t != null)))
            return false;

        foreach (PlatformIcon icon in icons)
        {
            icon.SetTextures(layers);
        }

        PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, icons);
        return true;
    }
#endif

    private static Texture2D Load(string name)
    {
        return AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + name + ".png");
    }
}
