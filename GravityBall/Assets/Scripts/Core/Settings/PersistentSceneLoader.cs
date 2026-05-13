using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PersistentSceneLoader : MonoBehaviour
{
    public static PersistentSceneLoader Instance;

    private void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    // LOAD SINGLE
    public void LoadSingleScene(string sceneName)
    {
        LoadingScreen.Instance.LoadScene(
            sceneName,
            LoadSceneMode.Single
        );
    }

    // LOAD ADDITIVE
    public void LoadAdditiveScene(string sceneName)
    {
        Scene scene = SceneManager.GetSceneByName(sceneName);

        if (scene.isLoaded)
        {
            Debug.Log(sceneName + " already loaded.");
            return;
        }

        LoadingScreen.Instance.LoadScene(
            sceneName,
            LoadSceneMode.Additive
        );
    }

    // UNLOAD
    public void UnloadScene(string sceneName)
    {
        Scene scene = SceneManager.GetSceneByName(sceneName);

        if (!scene.isLoaded)
        {
            Debug.Log(sceneName + " is not loaded.");
            return;
        }

        SceneManager.UnloadSceneAsync(sceneName);

        Debug.Log("Unloaded: " + sceneName);
    }

    // SWITCH SCENES
    public void SwitchScene(
        string newScene,
        params string[] unloadScenes
    )
    {
        LoadSingleScene(newScene);

        foreach (string scene in unloadScenes)
        {
            if (SceneManager.GetSceneByName(scene).isLoaded)
            {
                SceneManager.UnloadSceneAsync(scene);
            }
        }
    }

    // RELOAD CURRENT
    public void ReloadCurrentScene()
    {
        Scene currentScene =
            SceneManager.GetActiveScene();

        LoadSingleScene(currentScene.name);
    }
    public void LoadLevelWithUI(string levelName, string additiveName)
    {
        StartCoroutine(LoadLevelWithUIRoutine(levelName, additiveName));
    }
    IEnumerator LoadLevelWithUIRoutine(string levelName, string additiveName)
    {
        // Load level first
        LoadingScreen.Instance.LoadScene(
            levelName,
            LoadSceneMode.Single
        );



        UnloadScene(additiveName);
        yield return null;
        // Load UI
        LoadAdditiveScene(additiveName);

        // Set active scene
        SetActiveScene(levelName);
    }
    public void SetActiveScene(string sceneName)
    {
        Scene scene = SceneManager.GetSceneByName(sceneName);

        if (!scene.isLoaded)
        {
            Debug.Log(sceneName + " is not loaded.");
            return;
        }

        SceneManager.SetActiveScene(scene);

        Debug.Log("Active Scene Set: " + sceneName);
    }
}