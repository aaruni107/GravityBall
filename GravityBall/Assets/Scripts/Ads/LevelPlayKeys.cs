using UnityEngine;

// Paste the values from the LevelPlay dashboard into
// Assets/Resources/LevelPlayKeys.asset. An ad type left empty is not shown.
public class LevelPlayKeys : ScriptableObject
{
    [SerializeField] private string m_androidAppKey = "";
    [SerializeField] private string m_rewardedAdUnitId = "";
    [SerializeField] private string m_bannerAdUnitId = "";
    [SerializeField] private string m_interstitialAdUnitId = "";

    public string AndroidAppKey => m_androidAppKey.Trim();
    public string RewardedAdUnitId => m_rewardedAdUnitId.Trim();
    public string BannerAdUnitId => m_bannerAdUnitId.Trim();
    public string InterstitialAdUnitId => m_interstitialAdUnitId.Trim();
}
