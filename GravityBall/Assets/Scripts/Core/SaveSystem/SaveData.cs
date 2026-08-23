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

    // SAVED BALL
    [SerializeField]
    private string savedBall = "WoodenBall";

    public string SavedBall
    {
        get => savedBall;

        set
        {
            savedBall = value;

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