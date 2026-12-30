using UnityEngine;

public class QuitButton : MonoBehaviour
{
    public void OnQuitButtonClick()
    {
        ExitPopup.AskToQuit();
    }
}
