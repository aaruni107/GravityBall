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
#else
        Application.Quit();
#endif
    }
}
