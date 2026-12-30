using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameUIManager : MonoBehaviour, IObserver
{

    [SerializeField] private GameObject m_endUiPanel;
    [SerializeField] private GameObject m_nextLevelButton;
    [SerializeField] private GameObject m_PauseUIPanel;
    [SerializeField] private GameObject m_SettingsPanel;
    [SerializeField] private TMP_Text m_coinsVal;
    [SerializeField] private Slider m_sensySlider;
    [SerializeField] private Slider m_zoomSlider;
    public static GameUIManager instance;
    private string m_Scenename;
    private bool m_levelEnded;
    public void OnObserved(params object[] args)
    {
        string cmd = args[0].ToString();
        if (cmd == "GameEnd")
        {
            EndLevel(false);
        }
        if (cmd == "PlayerWon")
        {
            EndLevel(true);
        }
    }

    private void EndLevel(bool won)
    {
        // The ball can still fall after winning
        if (m_levelEnded)
            return;

        m_levelEnded = true;
        m_nextLevelButton.SetActive(won && Application.CanStreamedLevelBeLoaded(NextLevelName()));
        StartCoroutine(ShowEndMenu());
    }

    // An ad comes before the end menu, so it never follows a tap on Next Level
    private IEnumerator ShowEndMenu()
    {
        if (InterstitialAds.IsDue)
        {
            // Time to stop tapping, so the ad isn't clicked by accident
            yield return new WaitForSecondsRealtime(1f);
        }

        InterstitialAds.ShowThen(() => UIManager.Instance.Push(m_endUiPanel));
    }

    private string NextLevelName()
    {
        string[] parts = m_Scenename.Split('_');
        return parts.Length > 1 && int.TryParse(parts[1], out int level) ? $"Level_{level + 1}" : "";
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instance=this;
        Sender.OnParamsEvent += OnObserved;
        Sender.SendParams("SensySlider", m_sensySlider);
        Sender.SendParams("ZoomSlider", m_zoomSlider);
        m_Scenename =  SceneManager.GetActiveScene().name;
       
    }

    public void Pause()
    {
        Sender.SendParams("GamePaused", true);
        Time.timeScale = 0;
        UIManager.Instance.Push(m_PauseUIPanel);
    }
    public void UnPause()
    {
        Sender.SendParams("GamePaused", false);
        Time.timeScale = 1;
        UIManager.Instance.Pop();
    }
    public void Restart()
    {
        LoadLevel(m_Scenename);
    }
    public void NextLevel()
    {
        LoadLevel(NextLevelName());
    }
    private void LoadLevel(string levelName)
    {
        Time.timeScale = 1;
        UIManager.Instance.Clear();
        PersistentSceneLoader.Instance.LoadLevelWithUI(levelName, "GameUI");
    }
    public void MainMenu()
    {
        ExitPopup.Ask("Main Menu", "Are you sure you want to leave?", () =>
        {
            Time.timeScale = 1;
            PersistentSceneLoader.Instance.SwitchScene("MainMenu");
        });
    }
    public void Settings()
    {
        UIManager.Instance.Push(m_SettingsPanel);
    }
    public void Exit()
    {
        ExitPopup.AskToQuit();
    }
    // Update is called once per frame
    void OnDestroy()
    {
        Sender.OnParamsEvent -= OnObserved;
    }
    public void SetCoinText()
    {
        m_coinsVal.text = GameManager.instance.m_coin.ToString();
    }
}
