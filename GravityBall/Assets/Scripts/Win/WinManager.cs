using UnityEngine;

public class WinManager : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            GameManager.instance.m_win = true;
            SaveSystem.CurrentSave.Coins +=GameManager.instance.m_coin;
            Sender.SendParams("PlayerWon");
        }
    }

}
