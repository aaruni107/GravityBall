#if UNITY_ANDROID
using System;
using System.Collections;
using System.Threading;
using Unity.Services.LevelPlay;
using UnityEngine;

// Connects Unity LevelPlay to the game: rewarded ads for the main menu timeline, a
// banner at the bottom of the screen and skippable ads between levels. With the
// editor set to another platform none of this runs.
public class LevelPlayAds : MonoBehaviour, IRewardedAdNetwork, IInterstitialAdNetwork
{
    private const float RetrySeconds = 30f;

    private LevelPlayKeys m_keys;
    private SynchronizationContext m_mainThread;
    private bool m_adsCreated;

    private LevelPlayRewardedAd m_rewarded;
    private Action m_onRewarded;
    private Action m_onRewardedClosed;

    private LevelPlayInterstitialAd m_interstitial;
    private Action m_onInterstitialClosed;

    private LevelPlayBannerAd m_banner;

    bool IRewardedAdNetwork.IsReady => m_rewarded != null && m_rewarded.IsAdReady();
    bool IInterstitialAdNetwork.IsReady => m_interstitial != null && m_interstitial.IsAdReady();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        LevelPlayKeys keys = Resources.Load<LevelPlayKeys>("LevelPlayKeys");
        if (keys == null || keys.AndroidAppKey == "")
        {
            Debug.LogWarning("The LevelPlay app key is empty, so there are no real ads. Fill in Assets/Resources/LevelPlayKeys.");
            return;
        }

        GameObject host = new GameObject("LevelPlayAds");
        DontDestroyOnLoad(host);
        host.AddComponent<LevelPlayAds>().Connect(keys);
    }

    private void Connect(LevelPlayKeys keys)
    {
        m_keys = keys;
        m_mainThread = SynchronizationContext.Current;

        if (keys.RewardedAdUnitId != "")
            RewardedAds.Network = this;
        if (keys.InterstitialAdUnitId != "")
            InterstitialAds.Network = this;

        LevelPlay.OnInitSuccess += OnInitSuccess;
        LevelPlay.OnInitFailed += OnInitFailed;
        ProtectChildren();
        Init();
    }

    private void OnDestroy()
    {
        LevelPlay.OnInitSuccess -= OnInitSuccess;
        LevelPlay.OnInitFailed -= OnInitFailed;
        m_rewarded?.Dispose();
        m_interstitial?.Dispose();
        m_banner?.Dispose();
    }

    // Children play this game, so every player is treated as a child: no personalised
    // ads, no advertising ID, and only ad services Google accepts for children.
    // Must run before LevelPlay starts. ChildSafeBuild removes the matching permissions.
    private static void ProtectChildren()
    {
        LevelPlayPrivacySettings.SetCOPPA(true);
        LevelPlayPrivacySettings.SetGDPRConsent(false);
        LevelPlayPrivacySettings.SetCCPA(true);
        LevelPlay.SetMetaData("is_child_directed", "true");
        LevelPlay.SetMetaData("is_deviceid_optout", "true");
        LevelPlay.SetMetaData("Google_Family_Self_Certified_SDKS", "true");
    }

    private void Init()
    {
        LevelPlay.Init(m_keys.AndroidAppKey);
    }

    private void OnInitSuccess(LevelPlayConfiguration configuration)
    {
        OnMainThread(CreateAds);
    }

    private void OnInitFailed(LevelPlayInitError error)
    {
        RetryLater("LevelPlay did not start: " + error, Init);
    }

    private void CreateAds()
    {
        if (m_adsCreated)
            return;

        m_adsCreated = true;

        if (m_keys.RewardedAdUnitId != "")
            CreateRewarded();
        if (m_keys.InterstitialAdUnitId != "")
            CreateInterstitial();
        if (m_keys.BannerAdUnitId != "")
            CreateBanner();
    }

    // ----------------- REWARDED -----------------
    private void CreateRewarded()
    {
        m_rewarded = new LevelPlayRewardedAd(m_keys.RewardedAdUnitId);
        m_rewarded.OnAdLoadFailed += error => RetryLater("No rewarded ad loaded: " + error, m_rewarded.LoadAd);
        // May arrive after OnAdClosed, so the reward never depends on the order
        m_rewarded.OnAdRewarded += (info, reward) => OnMainThread(() => m_onRewarded?.Invoke());
        m_rewarded.OnAdClosed += info => OnMainThread(FinishRewarded);
        m_rewarded.OnAdDisplayFailed += (info, error) =>
        {
            Debug.LogWarning("Rewarded ad could not be shown: " + error);
            OnMainThread(FinishRewarded);
        };
        m_rewarded.LoadAd();
    }

    void IRewardedAdNetwork.Show(Action onRewarded, Action onClosed)
    {
        m_onRewarded = onRewarded;
        m_onRewardedClosed = onClosed;
        m_rewarded.ShowAd();
    }

    private void FinishRewarded()
    {
        m_onRewardedClosed?.Invoke();
        m_rewarded.LoadAd();
    }

    // ----------------- BETWEEN LEVELS -----------------
    private void CreateInterstitial()
    {
        m_interstitial = new LevelPlayInterstitialAd(m_keys.InterstitialAdUnitId);
        m_interstitial.OnAdLoadFailed += error => RetryLater("No full-screen ad loaded: " + error, m_interstitial.LoadAd);
        m_interstitial.OnAdClosed += info => OnMainThread(FinishInterstitial);
        m_interstitial.OnAdDisplayFailed += (info, error) =>
        {
            Debug.LogWarning("Full-screen ad could not be shown: " + error);
            OnMainThread(FinishInterstitial);
        };
        m_interstitial.LoadAd();
    }

    void IInterstitialAdNetwork.Show(Action onClosed)
    {
        m_onInterstitialClosed = onClosed;
        m_interstitial.ShowAd();
    }

    private void FinishInterstitial()
    {
        // Cleared first so the game never continues twice
        Action onClosed = m_onInterstitialClosed;
        m_onInterstitialClosed = null;
        onClosed?.Invoke();
        m_interstitial.LoadAd();
    }

    // ----------------- BANNER -----------------
    private void CreateBanner()
    {
        LevelPlayBannerAd.Config config = new LevelPlayBannerAd.Config.Builder()
            .SetSize(LevelPlayAdSize.BANNER)
            .SetPosition(LevelPlayBannerPosition.BottomCenter)
            .SetRespectSafeArea(true)
            .Build();

        // Stays on screen across scenes: main menu and levels
        m_banner = new LevelPlayBannerAd(m_keys.BannerAdUnitId, config);
        m_banner.OnAdLoadFailed += error => RetryLater("No banner loaded: " + error, m_banner.LoadAd);
        m_banner.LoadAd();
    }

    // ----------------- HELPERS -----------------
    private void RetryLater(string problem, Action action)
    {
        Debug.LogWarning(problem);
        OnMainThread(() => StartCoroutine(Retry(action)));
    }

    private IEnumerator Retry(Action action)
    {
        yield return new WaitForSecondsRealtime(RetrySeconds);
        action();
    }

    // LevelPlay may call back from another thread, where Unity objects can't be used
    private void OnMainThread(Action action)
    {
        m_mainThread.Post(_ =>
        {
            if (this != null)
                action();
        }, null);
    }
}
#endif
