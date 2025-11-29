using UnityEngine;

public class JumpButton : MonoBehaviour
{
    public void PressJump()
    {
        Sender.SendParams("JumpPressed");
        Debug.Log("Pressed");
    }
}
