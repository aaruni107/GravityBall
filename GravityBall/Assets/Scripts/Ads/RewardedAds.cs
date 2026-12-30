using System;
using System.Threading.Tasks;

// What an ad service has to provide. onRewarded: the ad was watched and the
// player earned the coins. onClosed: the ad is gone. They can come in any order.
public interface IRewardedAdNetwork
{
    bool IsReady { get; }
    void Show(Action onRewarded, Action onClosed);
}

public static class RewardedAds
{
    // Set by LevelPlayAds once its keys are filled in. Without them a phone build
    // has no ads, so the popup stays hidden and gives no coins.
#if UNITY_EDITOR
    public static IRewardedAdNetwork Network = new EditorTestAd();
#else
    public static IRewardedAdNetwork Network;
#endif

    private static bool s_playing;

    public static bool IsReady => !s_playing && Network != null && Network.IsReady;

    // Shows an ad and pays for it. onPaid gets the coins, and may come after onClosed.
    public static void Watch(Action<int> onPaid, Action onClosed)
    {
        bool paid = false;
        s_playing = true;

        Network.Show(() =>
        {
            // One ad pays once
            if (paid)
                return;

            paid = true;
            InterstitialAds.Postpone();
            int coins = SaveSystem.CurrentSave.RewardForAd();
            Sender.SendParams("CoinPicked");
            Sender.SendParams("CoinsChanged");
            onPaid(coins);
        }, () =>
        {
            s_playing = false;
            onClosed();
        });
    }

    // Play mode can stop during an ad and start again without resetting this
    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        s_playing = false;
    }
}

#if UNITY_EDITOR
// Stands in for a real ad while playing in the editor
public class EditorTestAd : IRewardedAdNetwork
{
    public bool IsReady => true;

    public async void Show(Action onRewarded, Action onClosed)
    {
        await Task.Delay(2000);

        if (UnityEngine.Application.isPlaying)
        {
            onRewarded();
            onClosed();
        }
    }
}
#endif
