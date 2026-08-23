using UnityEngine;

public class WinManager : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            GameManager.instance.m_win = true;
            SaveSystem.CurrentSave.Coins +=GameManager.instance.m_coin;
            string[] sceneName = PersistentSceneLoader.Instance.GetCurrentActiveScene().Split("_");
            int level=0;
            if (sceneName.Length > 1)
            {
                level = int.Parse(sceneName[1]) ;
            }
            if (level>SaveSystem.CurrentSave.Level)
            {
                SaveSystem.CurrentSave.Level++;
            }
            Sender.SendParams("PlayerWon");
        }
    }

}
