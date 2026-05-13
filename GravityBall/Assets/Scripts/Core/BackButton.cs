using UnityEngine;

public class BackButton : MonoBehaviour
{
    
    public void Back()
    {
        UIManager.Instance.Pop();
    }
}
