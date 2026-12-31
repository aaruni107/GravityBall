using UnityEngine;
using UnityEngine.UI;

// Asks whether ads may use the player's data. There is no close button: the
// player has to pick one, and both answers let them play.
public class ConsentPopup : MonoBehaviour
{
    private static ConsentPopup s_open;

    [Tooltip("Show the message in the editor, as if the player were in Europe. Does nothing on phones.")]
    [SerializeField] private bool m_testInEditor;
    [Tooltip("Web address of your privacy policy. The link is hidden while this is empty.")]
    [SerializeField] private string m_privacyPolicyUrl = "";
    [SerializeField] private Button m_acceptButton;
    [SerializeField] private Button m_declineButton;
    [SerializeField] private Button m_privacyPolicyButton;

    private static ConsentPopup Prefab => Resources.Load<ConsentPopup>("ConsentPopup");

    public static bool TestInEditor => Prefab.m_testInEditor;
    public static string PrivacyPolicyUrl => Prefab.m_privacyPolicyUrl.Trim();

    public static void Show()
    {
        if (s_open != null)
            return;

        s_open = Instantiate(Prefab);
        DontDestroyOnLoad(s_open.gameObject);
    }

    private void Awake()
    {
        GameAudio.AddClicks(gameObject);
        m_acceptButton.onClick.AddListener(() => Choose(AdChoice.Accepted));
        m_declineButton.onClick.AddListener(() => Choose(AdChoice.Declined));
        m_privacyPolicyButton.onClick.AddListener(() => Application.OpenURL(PrivacyPolicyUrl));
        m_privacyPolicyButton.gameObject.SetActive(PrivacyPolicyUrl != "");
    }

    private void Choose(AdChoice choice)
    {
        AdConsent.Choice = choice;
        Destroy(gameObject);
    }
}
