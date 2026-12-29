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