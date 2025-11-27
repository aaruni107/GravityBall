using System;
using UnityEngine;

public class Sender : MonoBehaviour
{
    public static Sender Instance;
    public static event Action<string> _stringAction;
    public static event Action<int> _intAction;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(Instance);
        }
    }
    public static void UpdateString(string msg)
    {
        _stringAction?.Invoke(msg);
    }
    public static void UpdateInt(int value)
    {
        _intAction?.Invoke(value);
    }
}
