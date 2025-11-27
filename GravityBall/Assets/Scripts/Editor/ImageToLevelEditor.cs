// Place this file in Assets/Editor/ImageToLevelEditor.cs
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class ImageToLevelEditor : EditorWindow
{
    Texture2D sourceImage;

    // Prefabs to place
    GameObject platformPrefab;
    GameObject coinPrefab;
    GameObject ballPrefab;

    // Color mapping (default tuned for your provided image)
    Color platformColor = new Color(0.58f, 0.36f, 0.23f); // brown-ish (approx)
    Color coinColor = new Color(1f, 0.84f, 0.0f); // yellow
    Color ballColor = Color.white;

    // Generation options
    float spacing = 1.0f;        // world units between pixel->tile centers
    float heightOffset = 0.0f;   // y offset for placed prefabs
    float colorThreshold = 0.18f; // color distance threshold
    bool flipY = true;           // treat image top as world +Z
    bool useAlphaAsMask = true;  // if image uses alpha to indicate tiles
    bool instantiateAsPrefab = true; // use PrefabUtility to preserve prefab connection

    // Parent & cleanup
    string parentName = "ImageLevel";
    bool clearExisting = true;

    // Randomization
    bool randomizeRotation = false;
    Vector2 randomRotationMinMax = new Vector2(0f, 360f);
    Vector2 randomScale = new Vector2(1f, 1f);

    // Helpers
    Vector2 scroll;

    [MenuItem("Window/Image To Level")]
    static void ShowWindow()
    {
        GetWindow<ImageToLevelEditor>("Image To Level");
    }

    void OnGUI()
    {
        scroll = EditorGUILayout.BeginScrollView(scroll);

        EditorGUILayout.LabelField("Source Image → Level Generator", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        sourceImage = (Texture2D)EditorGUILayout.ObjectField("Source Image (Read/Write)", sourceImage, typeof(Texture2D), false);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Prefabs (assign as needed)", EditorStyles.boldLabel);
        platformPrefab = (GameObject)EditorGUILayout.ObjectField("Platform Prefab", platformPrefab, typeof(GameObject), false);
        coinPrefab = (GameObject)EditorGUILayout.ObjectField("Coin Prefab", coinPrefab, typeof(GameObject), false);
        ballPrefab = (GameObject)EditorGUILayout.ObjectField("Ball Prefab (optional)", ballPrefab, typeof(GameObject), false);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Color Mapping (pick the sample colors you want)", EditorStyles.boldLabel);
        platformColor = EditorGUILayout.ColorField("Platform Color (target)", platformColor);
        coinColor = EditorGUILayout.ColorField("Coin Color (target)", coinColor);
        ballColor = EditorGUILayout.ColorField("Ball Color (target)", ballColor);
        colorThreshold = EditorGUILayout.Slider("Color Threshold", colorThreshold, 0.01f, 1f);
        useAlphaAsMask = EditorGUILayout.Toggle("Use Alpha as mask", useAlphaAsMask);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Placement Options", EditorStyles.boldLabel);
        spacing = EditorGUILayout.FloatField("Spacing (world units)", spacing);
        heightOffset = EditorGUILayout.FloatField("Y Height Offset", heightOffset);
        flipY = EditorGUILayout.Toggle("Flip Y (image top -> +Z)", flipY);
        parentName = EditorGUILayout.TextField("Parent Object Name", parentName);
        clearExisting = EditorGUILayout.Toggle("Clear existing parent with same name", clearExisting);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Randomization / Transform", EditorStyles.boldLabel);
        randomizeRotation = EditorGUILayout.Toggle("Randomize Rotation Y", randomizeRotation);
        randomRotationMinMax = EditorGUILayout.Vector2Field("Rotation Range (min,max)", randomRotationMinMax);
        randomScale = EditorGUILayout.Vector2Field("Scale Range (min,max)", randomScale);

        EditorGUILayout.Space();
        if (GUILayout.Button("Generate From Image"))
        {
            if (sourceImage == null)
            {
                EditorUtility.DisplayDialog("Missing image", "Please assign a source Texture2D (Read/Write enabled).", "OK");
            }
            else if (platformPrefab == null && coinPrefab == null && ballPrefab == null)
            {
                EditorUtility.DisplayDialog("Missing prefabs", "Assign at least one prefab (platform, coin, or ball).", "OK");
            }
            else
            {
                GenerateLevel();
            }
        }

        if (GUILayout.Button("Clear Parent GameObject (delete \"" + parentName + "\")"))
        {
            ClearParentImmediate();
        }

        EditorGUILayout.EndScrollView();
    }

    void ClearParentImmediate()
    {
        GameObject existing = GameObject.Find(parentName);
        if (existing != null)
        {
            if (EditorUtility.DisplayDialog("Delete parent?", "Are you sure you want to delete the existing parent object and all children?", "Yes", "No"))
            {
                Undo.DestroyObjectImmediate(existing);
            }
        }
        else
        {
            EditorUtility.DisplayDialog("Not found", "No existing parent with that name was found in the scene.", "OK");
        }
    }

    void GenerateLevel()
    {
        if (sourceImage == null) return;

        // Ensure texture is readable
        string path = AssetDatabase.GetAssetPath(sourceImage);
        TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti != null && !ti.isReadable)
        {
            if (!EditorUtility.DisplayDialog("Texture not readable", "The source texture is not set to Read/Write. Set it now automatically?", "Yes", "No"))
                return;

            ti.isReadable = true;
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }

        Color[] pixels = sourceImage.GetPixels();
        int w = sourceImage.width;
        int h = sourceImage.height;

        // Create or clear parent
        GameObject parent = GameObject.Find(parentName);
        if (parent != null && clearExisting)
        {
            if (EditorUtility.DisplayDialog("Parent exists", $"Parent '{parentName}' already exists. Clear its children?", "Clear", "Cancel"))
            {
                Undo.RegisterCompleteObjectUndo(parent, "Clear Parent Children");
                List<GameObject> children = new List<GameObject>();
                for (int i = parent.transform.childCount - 1; i >= 0; i--)
                {
                    var c = parent.transform.GetChild(i).gameObject;
                    children.Add(c);
                }
                foreach (var c in children) Undo.DestroyObjectImmediate(c);
            }
            else return;
        }
        else if (parent == null)
        {
            parent = new GameObject(parentName);
            Undo.RegisterCreatedObjectUndo(parent, "Create Parent");
        }

        // We'll create objects under parent
        int created = 0;
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                Color pixel = pixels[y * w + x];

                // Optionally use alpha as mask
                if (useAlphaAsMask && pixel.a < 0.1f) continue;

                // Determine world coordinates:
                // image bottom-left -> world (0,0) ; we map Y->Z (top of image => +Z if flipY)
                float worldX = (x - w * 0.5f) * spacing;
                int sampledY = flipY ? (h - 1 - y) : y;
                float worldZ = (sampledY - h * 0.5f) * spacing;
                Vector3 pos = new Vector3(worldX, heightOffset, worldZ);

                // Match colors by Euclidean distance in RGB
                if (PrefabMatch(pixel, platformColor))
                {
                    if (platformPrefab != null)
                    {
                        CreateInstanceAt(platformPrefab, pos, parent.transform);
                        created++;
                    }
                    continue;
                }

                if (PrefabMatch(pixel, coinColor))
                {
                    if (coinPrefab != null)
                    {
                        CreateInstanceAt(coinPrefab, pos, parent.transform);
                        created++;
                    }
                    continue;
                }

                if (PrefabMatch(pixel, ballColor))
                {
                    if (ballPrefab != null)
                    {
                        CreateInstanceAt(ballPrefab, pos, parent.transform);
                        created++;
                    }
                    continue;
                }

                // If pixel is not close to any target color but not transparent, optionally treat as platform:
                // (Uncomment to enable fallback)
                // if (pixel.a > 0.1f) { if (platformPrefab != null) CreateInstanceAt(platformPrefab,pos,parent.transform); }
            }
        }

        EditorUtility.DisplayDialog("Generate Complete", $"Placed {created} objects under '{parentName}'.", "OK");
    }

    bool PrefabMatch(Color a, Color b)
    {
        float dist = ColorDistance(a, b);
        return dist <= colorThreshold;
    }

    static float ColorDistance(Color a, Color b)
    {
        float dr = a.r - b.r;
        float dg = a.g - b.g;
        float db = a.b - b.b;
        return Mathf.Sqrt(dr * dr + dg * dg + db * db);
    }

    void CreateInstanceAt(GameObject prefab, Vector3 pos, Transform parent)
    {
        GameObject go = null;
        if (instantiateAsPrefab)
        {
            // Instantiate as prefab instance so it remains linked to prefab
#if UNITY_2018_3_OR_NEWER
            go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.identity;
            go.transform.SetParent(parent, true);
#else
            go = (GameObject)PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            go.transform.position = pos;
            go.transform.rotation = Quaternion.identity;
            go.transform.parent = parent;
#endif
        }
        else
        {
            go = (GameObject)PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            if (go == null) go = (GameObject)GameObject.Instantiate(prefab);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.identity;
            go.transform.SetParent(parent, true);
        }

        // random rotation Y
        if (randomizeRotation)
        {
            float r = Random.Range(randomRotationMinMax.x, randomRotationMinMax.y);
            go.transform.Rotate(Vector3.up, r, Space.World);
        }

        // random uniform scale
        if (randomScale.x != 1f || randomScale.y != 1f)
        {
            float s = Random.Range(randomScale.x, randomScale.y);
            go.transform.localScale = go.transform.localScale * s;
        }

        Undo.RegisterCreatedObjectUndo(go, "Create Generated Object");
    }
}
