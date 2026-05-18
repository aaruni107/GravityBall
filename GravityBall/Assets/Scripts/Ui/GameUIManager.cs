using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameUIManager : MonoBehaviour, IObserver
{

    [SerializeField] private GameObject m_endUiPanel;
    [SerializeField] private GameObject m_PauseUIPanel;
    [SerializeField] private GameObject m_SettingsPanel;
    [SerializeField] private TMP_Text m_coinsVal;
    [SerializeField] private Slider m_sensySlider;
    [SerializeField] private Slider m_zoomSlider;
    public static GameUIManager instance;
    private string m_Scenename;
    public void OnObserved(params object[] args)
    {
        string cmd = args[0].ToString();
        if (cmd == "GameEnd")
        {
            UIManager.Instance.Push(m_endUiPanel);
        }
        if (cmd == "PlayerWon")
        {

            UIManager.Instance.Push(m_endUiPanel);
        }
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
        Time.timeScale = 1;
        UIManager.Instance.Clear();
        PersistentSceneLoader.Instance.LoadLevelWithUI(m_Scenename, "GameUI");
    }
    public void MainMenu()
    {
        Time.timeScale = 1;
        PersistentSceneLoader.Instance.SwitchScene("MainMenu");
    }
    public void Settings()
    {
        UIManager.Instance.Push(m_SettingsPanel);
    }
    public void Exit()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
       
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
