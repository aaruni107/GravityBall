using System;
using UnityEngine;

// What an ad service has to provide for skippable full-screen ads. onClosed must
// be called once the ad is gone, also when it could not be shown.
public interface IInterstitialAdNetwork
{
    bool IsReady { get; }
    void Show(Action onClosed);
}

// Skippable ad between levels. Google Play does not allow these at the start of a
// level, so it is shown after a win or loss, before the end menu opens.
public static class InterstitialAds
{
    private const float MinutesBetweenAds = 2f;

    // Set by LevelPlayAds. Without it the game simply carries on without an ad.
    public static IInterstitialAdNetwork Network;

    private static float s_lastAdTime;
    private static bool s_showing;

    // True when enough time has passed and an ad is ready to show
    public static bool IsDue => Time.unscaledTime - s_lastAdTime >= MinutesBetweenAds * 60f
        && Network != null && Network.IsReady;

    // Shows an ad if one is due, then runs next
    public static void ShowThen(Action next)
    {
        if (s_showing)
            return;

        if (!IsDue)
        {
            next();
            return;
        }

        s_showing = true;
        Network.Show(() =>
        {
            s_showing = false;
            Postpone();
            next();
        });
    }

    // Starts the wait again, e.g. after the player chose to watch another ad
    public static void Postpone()
    {
        s_lastAdTime = Time.unscaledTime;
    }
}
