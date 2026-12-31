using UnityEngine;
using UnityEngine.UI;

// Opens the privacy policy in the browser. Google Play wants every player to be
// able to reach it from inside the game.
public class PrivacyPolicyButton : MonoBehaviour
{
    private const string Url = "https://aaruni107.github.io/GravityBall/privacy-policy.html";

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() => Application.OpenURL(Url));
    }
}
