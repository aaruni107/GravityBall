using System;
using UnityEngine;

public class Sender : MonoBehaviour
{
    public static event Action<object[]> OnParamsEvent;

    // Method with params
    public static void SendParams(params object[] args)
    {
        OnParamsEvent?.Invoke(args);
    }


}
