using UnityEngine;

public class JumpButton : MonoBehaviour
{
    public void PressJump()
    {
        Sender.UpdateString("JumpPressed");
    }
}
