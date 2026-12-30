using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    // COINS
    [SerializeField]
    private int coins = 0;

    public int Coins
    {
        get => coins;

        set
        {
            coins = value;

            SaveSystem.Save();
        }
    }

    // LEVEL
    [SerializeField]
    private int level = 1;

    public int Level
    {
        get => level;

        set
        {
            level = value;

            SaveSystem.Save();
        }
    }

    // CAMERA SENSITIVITY
    [SerializeField]
    private float cameraSensy = 0.5f;

    public float CameraSensy
    {
        get => cameraSensy;

        set
        {
            cameraSensy = value;

            SaveSystem.Save();
        }
    }

    // VOLUME
    [SerializeField]
    private float musicVolume = 0.6f;

    public float MusicVolume
    {
        get => musicVolume;

        set
        {
            musicVolume = value;

            SaveSystem.Save();
        }
    }

    [SerializeField]
    private float soundVolume = 1f;

    public float SoundVolume
    {
        get => soundVolume;

        set
        {
            soundVolume = value;

            SaveSystem.Save();
        }
    }

    // The only ball unlocked from the start
    public const string DefaultBall = "WoodenBall";

    // SAVED BALL
    [SerializeField]
    private string savedBall = DefaultBall;

    public string SavedBall
    {
        // Older saves may point at a ball that is now locked
        get => IsBallUnlocked(savedBall) ? savedBall : DefaultBall;

        set
        {
            savedBall = value;

            SaveSystem.Save();
        }
    }

    // UNLOCKED BALLS
    [SerializeField]
    private List<string> unlockedBalls = new List<string>();

    public bool IsBallUnlocked(string ballName)
    {
        return ballName == DefaultBall || unlockedBalls.Contains(ballName);
    }

    // Pays for the ball, unlocks it and starts using it
    public bool TryBuyBall(string ballName, int price)
    {
        if (IsBallUnlocked(ballName) || coins < price)
            return false;

        coins -= price;
        unlockedBalls.Add(ballName);
        savedBall = ballName;

        SaveSystem.Save();
        return true;
    }

    // ADS WATCHED TODAY
    public const int CoinsPerAd = 5;
    public const int DailyAdGoal = 5;
    // Total for reaching the goal; the last ad of the day makes up the difference
    public const int DailyAdCoins = 40;

    [SerializeField]
    private int adsWatched = 0;

    [SerializeField]
    private string lastAdDay = "";

    private static string Today => System.DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

    public int AdsWatchedToday => lastAdDay == Today ? adsWatched : 0;

    public int NextAdReward => AdReward(AdsWatchedToday);

    // Coins for one ad of the day; the first ad is number 0
    public static int AdReward(int number)
    {
        return number == DailyAdGoal - 1
            ? DailyAdCoins - CoinsPerAd * (DailyAdGoal - 1)
            : CoinsPerAd;
    }

    // Pays for one watched ad and returns the coins given
    public int RewardForAd()
    {
        int reward = NextAdReward;

        adsWatched = AdsWatchedToday + 1;
        lastAdDay = Today;
        coins += reward;

        SaveSystem.Save();
        return reward;
    }

    // AD CHOICE (only asked in Europe)
    [SerializeField]
    private AdChoice adChoice = AdChoice.NotAsked;

    public AdChoice AdChoice
    {
        get => adChoice;

        set
        {
            adChoice = value;

            SaveSystem.Save();
        }
    }

    // EXAMPLE FUTURE VARIABLE
    [SerializeField]
    private bool vibration = true;

    public bool Vibration
    {
        get => vibration;

        set
        {
            vibration = value;

            SaveSystem.Save();
        }
    }

    [SerializeField]
    private int maxLevel = 2;

    public int MaxLevel
    {
        get => maxLevel;
        set
        {
            maxLevel = value;
            SaveSystem.Save();
        }
    }
}