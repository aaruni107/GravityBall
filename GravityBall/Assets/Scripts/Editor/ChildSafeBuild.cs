#if UNITY_ANDROID
using System.IO;
using System.Xml;
using UnityEditor.Android;

// Google Play does not let games for children use the advertising ID. The ad SDKs add
// its permissions by themselves, so this removes them again from every Android build.
public class ChildSafeBuild : IPostGenerateGradleAndroidProject
{
    private const string AndroidNamespace = "http://schemas.android.com/apk/res/android";
    private const string ToolsNamespace = "http://schemas.android.com/tools";

    private static readonly string[] Permissions =
    {
        "com.google.android.gms.permission.AD_ID",
        "android.permission.ACCESS_ADSERVICES_AD_ID",
        "android.permission.ACCESS_ADSERVICES_ATTRIBUTION",
        "android.permission.ACCESS_ADSERVICES_TOPICS",
    };

    public int callbackOrder => 100;

    public void OnPostGenerateGradleAndroidProject(string unityLibraryPath)
    {
        // Only the launcher's manifest can overrule the ones of the SDKs
        string path = Path.Combine(unityLibraryPath, "..", "launcher", "src", "main", "AndroidManifest.xml");
        XmlDocument manifest = new XmlDocument();
        manifest.Load(path);

        foreach (string permission in Permissions)
        {
            XmlElement element = manifest.CreateElement("uses-permission");
            element.SetAttribute("name", AndroidNamespace, permission);
            element.SetAttribute("node", ToolsNamespace, "remove");
            manifest.DocumentElement.AppendChild(element);
        }

        manifest.Save(path);
    }
}
#endif
