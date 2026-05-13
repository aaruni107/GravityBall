using UnityEngine;

public class BallSelector : MonoBehaviour
{
    [SerializeField] private string m_ballName;
    public void SetBallSaveFile()
    {
        SaveSystem.CurrentSave.SavedBall = m_ballName;
        UIManager.Instance.Pop();
    }
}
