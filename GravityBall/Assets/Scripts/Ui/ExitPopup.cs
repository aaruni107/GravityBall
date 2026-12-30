using System;
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.UI;

// Asks "are you sure" before closing the game or leaving a level.
public class ExitPopup : MonoBehaviour
{
    private static ExitPopup s_open;

    [SerializeField] private TMP_Text m_titleText;
    [SerializeField] private TMP_Text m_messageText;
    [SerializeField] private Button m_yesButton;
    [SerializeField] private Button m_noButton;

    public static void AskToQuit()
    {
        Ask("Exit Game", "Are you sure you want to exit?", Quit);
    }

    public static void Ask(string title, string message, Action onYes)
    {
        if (s_open != null)
            return;

        s_open = Instantiate(Resources.Load<ExitPopup>("ExitPopup"));
        GameAudio.AddClicks(s_open.gameObject);
        s_open.m_titleText.text = title;
        s_open.m_messageText.text = message;
        s_open.m_yesButton.onClick.AddListener(() =>
        {
            s_open.Close();
            onYes();
        });
        s_open.m_noButton.onClick.AddListener(s_open.Close);
    }

    private void Close()
    {
        Destroy(gameObject);
    }

    private static void Quit()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#elif UNITY_ANDROID
        QuitAndroid();
#else
        Application.Quit();
#endif
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    // Application.Quit can freeze while Unity shuts down, and then the game
    // won't open again. Progress is saved as it changes, so it is safe to leave
    // the screen and end the app at once.
    private static void QuitAndroid()
    {
        using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using (AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
        {
            activity.Call("finishAndRemoveTask");
        }

        using (AndroidJavaClass process = new AndroidJavaClass("android.os.Process"))
        {
            process.CallStatic("killProcess", process.CallStatic<int>("myPid"));
        }
    }
#endif
}
