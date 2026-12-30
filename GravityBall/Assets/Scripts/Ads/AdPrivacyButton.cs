using UnityEngine;
using UnityEngine.UI;

// Lets players in Europe change their ad choice. Hidden for everyone else.
public class AdPrivacyButton : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(ConsentPopup.Show);
        gameObject.SetActive(AdConsent.IsRequired);
    }
}
