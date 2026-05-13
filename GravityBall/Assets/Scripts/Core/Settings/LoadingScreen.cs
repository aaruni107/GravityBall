using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    public static LoadingScreen Instance;

    [Header("UI")]
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private Slider progressBar;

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

        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }
    }

    public void LoadScene(
        string sceneName,
        LoadSceneMode mode
    )
    {
        StartCoroutine(
            LoadSceneCoroutine(
                sceneName,
                mode
            )
        );
    }

    IEnumerator LoadSceneCoroutine(
        string sceneName,
        LoadSceneMode mode
    )
    {
        // SHOW LOADING UI
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(true);
        }

        AsyncOperation operation =
            SceneManager.LoadSceneAsync(
                sceneName,
                mode
            );

        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            float progress =
                Mathf.Clamp01(
                    operation.progress / 0.9f
                );

            // UPDATE BAR
            if (progressBar != null)
            {
                progressBar.value = progress;
            }

            // FINISHED LOADING
            if (operation.progress >= 0.9f)
            {
                yield return new WaitForSeconds(0.3f);

                operation.allowSceneActivation = true;
            }

            yield return null;
        }

        // HIDE LOADING UI
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }
    }
}