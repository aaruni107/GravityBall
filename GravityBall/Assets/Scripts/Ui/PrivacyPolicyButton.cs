using UnityEngine;
using UnityEngine.UI;

// Opens the privacy policy in the browser. Google Play wants every player to be
// able to reach it from inside the game.
public class PrivacyPolicyButton : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() => Application.OpenURL(ConsentPopup.PrivacyPolicyUrl));
        gameObject.SetActive(ConsentPopup.PrivacyPolicyUrl != "");
    }
}
