using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Main menu timeline: one coin per ad watched today, with a bigger prize at the end.
// Stays hidden until the first reward ad has loaded, so players never see an offer
// they can't use.
public class AdTimeline : MonoBehaviour
{
    private const float SecondsBetweenChecks = 0.5f;

    private static readonly Color Gold = new Color(1f, 0.78f, 0.25f);
    private static readonly Color Dim = new Color(0.38f, 0.34f, 0.28f);

    [SerializeField] private TMP_Text m_titleText;
    [SerializeField] private Button m_watchButton;
    [SerializeField] private TMP_Text m_watchText;
    [Header("One of each per ad, in order")]
    [SerializeField] private Image[] m_coins;
    [SerializeField] private Image[] m_arcs;
    [SerializeField] private TMP_Text[] m_rewards;
    [Header("Lines between the coins")]
    [SerializeField] private Image[] m_lines;

    // Once an ad has loaded the timeline stays, even while the next one loads
    private static bool s_adHasLoaded;

    private CanvasGroup m_group;
    private bool m_watching;
    private int m_watched;
    private float m_nextCheck;

    private void Awake()
    {
        m_watchButton.onClick.AddListener(WatchAd);
        // Hidden through its transparency, because an inactive object could not notice the ad
        m_group = gameObject.AddComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        Refresh();
    }

    private void Update()
    {
        // Also notices ads that finish loading and a new day
        if (Time.unscaledTime >= m_nextCheck)
            Refresh();

        for (int i = 0; i < m_coins.Length; i++)
        {
            float pulse = i == m_watched ? 1f + 0.08f * Mathf.Sin(Time.unscaledTime * 4f) : 1f;
            m_coins[i].transform.localScale = Vector3.one * pulse;
        }
    }

    private void WatchAd()
    {
        if (!RewardedAds.IsReady)
            return;

        m_watching = true;
        Refresh();
        RewardedAds.Watch(coins => RefreshIfOpen(), () =>
        {
            m_watching = false;
            RefreshIfOpen();
        });
    }

    // The menu may be gone by the time an ad reports back
    private void RefreshIfOpen()
    {
        if (this != null)
            Refresh();
    }

    private void Refresh()
    {
        m_nextCheck = Time.unscaledTime + SecondsBetweenChecks;
        m_watched = Mathf.Min(SaveSystem.CurrentSave.AdsWatchedToday, SaveData.DailyAdGoal);
        bool done = m_watched == SaveData.DailyAdGoal;
        s_adHasLoaded |= RewardedAds.IsReady;
        SetVisible(s_adHasLoaded || m_watched > 0);

        for (int i = 0; i < m_coins.Length; i++)
        {
            bool earned = i < m_watched;
            m_coins[i].color = earned || i == m_watched ? Color.white : Dim;
            m_arcs[i].color = earned ? Gold : Dim;
            m_rewards[i].color = earned || i == m_watched ? Gold : Dim * 1.6f;
            m_rewards[i].text = $"+{SaveData.AdReward(i)}";
        }

        for (int i = 0; i < m_lines.Length; i++)
        {
            m_lines[i].color = i < m_watched - 1 ? Gold : Dim;
        }

        m_titleText.text = done
            ? $"Well done! {SaveData.DailyAdCoins} coins earned today"
            : $"Watch {SaveData.DailyAdGoal} ads today, get {SaveData.DailyAdCoins} coins";
        m_watchText.text = done ? "Done" : m_watching ? "Playing" : RewardedAds.IsReady ? "Watch" : "No ad yet";
        m_watchButton.interactable = !done && !m_watching && RewardedAds.IsReady;
    }

    private void SetVisible(bool visible)
    {
        m_group.alpha = visible ? 1f : 0f;
        m_group.interactable = visible;
        m_group.blocksRaycasts = visible;
    }

    // Play mode can start again without resetting this
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ForgetAd()
    {
        s_adHasLoaded = false;
    }
}
