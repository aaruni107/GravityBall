using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Offers coins for watching an ad when the game opens, then every few minutes.
// Waits for the main menu or the end-of-level screen, so it never interrupts a level.
public class AdRewardPopup : MonoBehaviour, IObserver
{
    private const float DelayBeforeOpening = 1.5f;

    [SerializeField] private float m_minutesBetweenPopups = 3f;
    [SerializeField] private GameObject m_panel;
    [SerializeField] private TMP_Text m_messageText;
    [SerializeField] private TMP_Text m_progressText;
    [SerializeField] private Button m_watchButton;
    [SerializeField] private Button m_closeButton;

    private float m_nextPopupTime;
    private float m_safeTime;
    private bool m_levelEnded;
    private bool m_rewarded;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        DontDestroyOnLoad(Instantiate(Resources.Load<GameObject>("AdRewardPopup")));
    }

    private void Awake()
    {
        GameAudio.AddClicks(gameObject);
        m_panel.SetActive(false);
        m_watchButton.onClick.AddListener(WatchAd);
        m_closeButton.onClick.AddListener(Close);

        Sender.OnParamsEvent += OnObserved;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        Sender.OnParamsEvent -= OnObserved;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void OnObserved(params object[] args)
    {
        string cmd = args[0].ToString();
        if (cmd == "PlayerWon" || cmd == "GameEnd")
        {
            m_levelEnded = true;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Single)
        {
            m_levelEnded = false;
        }
    }

    private void Update()
    {
        bool safe = m_levelEnded || SceneManager.GetActiveScene().name == "MainMenu";
        m_safeTime = safe ? m_safeTime + Time.unscaledDeltaTime : 0f;

        if (!m_panel.activeSelf && m_safeTime >= DelayBeforeOpening
            && Time.unscaledTime >= m_nextPopupTime && RewardedAds.IsReady)
        {
            Open();
        }
    }

    private void Open()
    {
        m_messageText.text = $"Watch a short ad and get {SaveSystem.CurrentSave.NextAdReward} coins";
        ShowProgress();
        SetButtons(true);
        m_panel.SetActive(true);
    }

    private void Close()
    {
        m_panel.SetActive(false);
        ScheduleNext();
    }

    private void WatchAd()
    {
        if (!RewardedAds.IsReady)
        {
            m_messageText.text = "No ad is ready right now. Try again soon.";
            return;
        }

        SetButtons(false);
        m_messageText.text = "Ad playing...";
        m_rewarded = false;
        RewardedAds.Watch(OnAdPaid, OnAdClosed);
    }

    private void OnAdPaid(int coins)
    {
        m_rewarded = true;
        m_messageText.text = $"You got {coins} coins!";
        ShowProgress();
    }

    private void OnAdClosed()
    {
        if (!m_rewarded)
        {
            m_messageText.text = "Watch the whole ad to get your coins.";
        }

        SetButtons(true);
    }

    private void ShowProgress()
    {
        int watched = Mathf.Min(SaveSystem.CurrentSave.AdsWatchedToday, SaveData.DailyAdGoal);
        m_progressText.text = watched < SaveData.DailyAdGoal
            ? $"Watch {SaveData.DailyAdGoal} ads today to get {SaveData.DailyAdCoins} coins in total ({watched}/{SaveData.DailyAdGoal})"
            : $"Daily goal done: {SaveData.DailyAdCoins} coins earned";
    }

    private void SetButtons(bool on)
    {
        m_watchButton.interactable = on;
        m_closeButton.interactable = on;
    }

    private void ScheduleNext()
    {
        m_nextPopupTime = Time.unscaledTime + m_minutesBetweenPopups * 60f;
    }
}
