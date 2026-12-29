using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// <summary>
/// Builds one card per Assets/Scenes/Levels/Level_N scene in the MainMenu level panel.
/// Run Tools > Rebuild Level Menu after adding levels. To restyle every card, edit LevelButton.prefab.
/// </summary>
public static class LevelMenuBuilder
{
    private const string MenuScene = "Assets/Scenes/MainMenu.unity";
    private const string LevelFolder = "Assets/Scenes/Levels";
    private const string ImageFolder = "Assets/UI/Image/LevelImages";
    private const string PrefabPath = "Assets/Prefabs/LevelButton.prefab";
    private const string LockSprite = ImageFolder + "/Lock.png";
    private const int Columns = 5;
    private const float TitleGap = 25f;
    private const int PictureSize = 256;

    [MenuItem("Tools/Rebuild Level Menu")]
    public static void Rebuild()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        int count = 0;
        while (File.Exists($"{LevelFolder}/Level_{count + 1}.unity"))
            count++;

        // Existing pictures are kept: delete one to have it taken again
        for (int level = 1; level <= count; level++)
        {
            if (!File.Exists(PicturePath(level)))
                TakePicture(level);
        }
        AssetDatabase.Refresh();

        for (int level = 1; level <= count; level++)
            ImportAsSprite(PicturePath(level));
        ImportAsSprite(LockSprite);

        BuildButtons(count);
    }

    private static string PicturePath(int level) => $"{ImageFolder}/level{level}.png";

    private static void BuildButtons(int count)
    {
        var scene = EditorSceneManager.OpenScene(MenuScene);
        LevelLoader loader = Object.FindFirstObjectByType<LevelLoader>(FindObjectsInactive.Include);
        SerializedObject data = new SerializedObject(loader);
        SerializedProperty buttons = data.FindProperty("m_allLevelBtn");
        SerializedProperty locks = data.FindProperty("m_lockImages");

        List<GameObject> oldButtons = Enumerable.Range(0, buttons.arraySize)
            .Select(i => (GameObject)buttons.GetArrayElementAtIndex(i).objectReferenceValue)
            .Where(button => button != null).ToList();
        Transform content = oldButtons[0].transform.parent;

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (prefab == null)
            prefab = CreatePrefab(oldButtons[0]);

        foreach (GameObject old in oldButtons)
            Object.DestroyImmediate(old);

        buttons.arraySize = count;
        locks.arraySize = count;
        for (int level = 1; level <= count; level++)
        {
            GameObject card = (GameObject)PrefabUtility.InstantiatePrefab(prefab, content);
            card.name = $"LevelButton_{level}";
            card.transform.Find("ButtonFrame").GetComponent<Image>().sprite = AssetDatabase.LoadAssetAtPath<Sprite>(PicturePath(level));
            card.transform.Find("Level").GetComponent<TMP_Text>().text = $"Level {level}";
            card.transform.Find("Level.1").GetComponent<TMP_Text>().text = level.ToString();
            UnityEventTools.AddIntPersistentListener(card.GetComponent<Button>().onClick, loader.LoadLevel, level);

            buttons.GetArrayElementAtIndex(level - 1).objectReferenceValue = card;
            locks.GetArrayElementAtIndex(level - 1).objectReferenceValue = card.transform.Find("Lock").gameObject;
        }
        data.ApplyModifiedPropertiesWithoutUndo();

        GridLayoutGroup grid = content.GetComponent<GridLayoutGroup>();
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = Columns;
        grid.spacing = new Vector2(70f, 45f);
        grid.padding.top = grid.padding.bottom = 40;

        if (!content.TryGetComponent(out ContentSizeFitter fitter))
            fitter = content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Drag to scroll: the default white scrollbars don't fit the frame
        ScrollRect scroll = content.GetComponentInParent<ScrollRect>(true);
        scroll.horizontal = false;
        foreach (Scrollbar bar in new[] { scroll.horizontalScrollbar, scroll.verticalScrollbar })
        {
            if (bar != null)
                bar.gameObject.SetActive(false);
        }
        scroll.horizontalScrollbar = scroll.verticalScrollbar = null;

        // Keep scrolled cards below the title frame on every screen shape
        RectTransform view = scroll.viewport;
        view.anchorMin = Vector2.zero;
        view.anchorMax = Vector2.one;
        view.offsetMin = Vector2.zero;
        view.offsetMax = new Vector2(0f, -TitleGap);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    // Uses the hand-made first card as the design and adds the locked look on top of its picture
    private static GameObject CreatePrefab(GameObject design)
    {
        GameObject copy = Object.Instantiate(design);
        copy.name = "LevelButton";
        Button button = copy.GetComponent<Button>();
        button.onClick = new Button.ButtonClickedEvent();

        // The lock overlay already shows the disabled state
        ColorBlock colors = button.colors;
        colors.disabledColor = Color.white;
        button.colors = colors;

        RectTransform picture = (RectTransform)copy.transform.Find("ButtonFrame");
        GameObject shade = new GameObject("Lock", typeof(RectTransform), typeof(Image));
        shade.layer = copy.layer;
        RectTransform shadeRect = (RectTransform)shade.transform;
        shadeRect.SetParent(copy.transform, false);
        shadeRect.SetSiblingIndex(picture.GetSiblingIndex() + 1);
        shadeRect.anchorMin = picture.anchorMin;
        shadeRect.anchorMax = picture.anchorMax;
        shadeRect.pivot = picture.pivot;
        shadeRect.anchoredPosition = picture.anchoredPosition;
        shadeRect.sizeDelta = picture.sizeDelta;
        Image shadeImage = shade.GetComponent<Image>();
        shadeImage.color = new Color(0.03f, 0.025f, 0.02f, 0.72f);
        shadeImage.raycastTarget = false;

        GameObject icon = new GameObject("Icon", typeof(RectTransform), typeof(Image));
        icon.layer = copy.layer;
        RectTransform iconRect = (RectTransform)icon.transform;
        iconRect.SetParent(shadeRect, false);
        iconRect.sizeDelta = new Vector2(68f, 68f);
        Image iconImage = icon.GetComponent<Image>();
        iconImage.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(LockSprite);
        iconImage.preserveAspect = true;
        iconImage.raycastTarget = false;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(copy, PrefabPath);
        Object.DestroyImmediate(copy);
        return prefab;
    }

    // Photographs the level from behind and above its first bridge
    private static void TakePicture(int level)
    {
        EditorSceneManager.OpenScene($"{LevelFolder}/Level_{level}.unity");
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.75f, 0.78f, 0.84f);

        // Leave out the cloud floor and light every level the same way
        foreach (LevelTrigger floor in Object.FindObjectsByType<LevelTrigger>(FindObjectsSortMode.None))
            floor.gameObject.SetActive(false);
        foreach (Light other in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            other.enabled = false;
        Light sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 2.8f;
        sun.color = new Color(1f, 0.95f, 0.85f);
        sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        List<Bounds> pieces = Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)
            .Select(piece => piece.bounds).ToList();
        Bounds all = pieces[0];
        pieces.ForEach(piece => all.Encapsulate(piece));

        Camera camera = new GameObject("Picture").AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.70f, 0.80f, 0.90f);
        camera.fieldOfView = 25f;
        camera.farClipPlane = 1500f;
        camera.aspect = 1f;

        // Put the level's longer side on the picture's diagonal and step back until every piece fits
        bool wide = all.size.x >= all.size.z;
        camera.transform.rotation = Quaternion.Euler(50f, wide ? 45f : -45f, 0f);
        Vector3 center = all.center;
        float distance = all.size.magnitude; // far enough that no piece is behind the camera
        do
        {
            distance += 2f;
            camera.transform.position = center - camera.transform.forward * distance;

            // Keep the path centred between the number and name plates
            List<Vector3> seen = pieces.Select(piece => camera.WorldToViewportPoint(piece.center)).ToList();
            float x = (seen.Min(point => point.x) + seen.Max(point => point.x)) * 0.5f - 0.5f;
            float y = (seen.Min(point => point.y) + seen.Max(point => point.y)) * 0.5f - 0.52f;
            float viewSize = 2f * distance * Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            center += (camera.transform.right * x + camera.transform.up * y) * viewSize * 0.5f;
            camera.transform.position = center - camera.transform.forward * distance;
        }
        while (distance < 900f && !pieces.All(piece => InView(camera, piece)));

        RenderTexture target = new RenderTexture(PictureSize * 4, PictureSize * 4, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        RenderTexture small = new RenderTexture(PictureSize * 2, PictureSize * 2, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        RenderTexture final = new RenderTexture(PictureSize, PictureSize, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        camera.targetTexture = target;
        camera.Render();
        Graphics.Blit(target, small);
        Graphics.Blit(small, final);

        RenderTexture.active = final;
        Texture2D picture = new Texture2D(PictureSize, PictureSize, TextureFormat.RGB24, false);
        picture.ReadPixels(new Rect(0, 0, PictureSize, PictureSize), 0, 0);
        File.WriteAllBytes(PicturePath(level), picture.EncodeToPNG());
        RenderTexture.active = null;
    }

    private static bool InView(Camera camera, Bounds piece)
    {
        Vector3 point = camera.WorldToViewportPoint(piece.center);
        // Leaves room for the number and name plates on the card
        return point.z > 0f && point.x > 0.1f && point.x < 0.9f && point.y > 0.2f && point.y < 0.84f;
    }

    private static void ImportAsSprite(string path)
    {
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer.textureType == TextureImporterType.Sprite)
            return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();
    }
}
