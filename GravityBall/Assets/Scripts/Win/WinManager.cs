using UnityEngine;

public class WinManager : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        // The ball can bounce on the finish, so only count the first touch
        if (collision.gameObject.tag == "Player" && !GameManager.instance.m_win)
        {
            GameManager.instance.m_win = true;
            string[] sceneName = PersistentSceneLoader.Instance.GetCurrentActiveScene().Split("_");
            int level=0;
            if (sceneName.Length > 1)
            {
                level = int.Parse(sceneName[1]) ;
            }
            // Save.Level is the highest unlocked level, so winning it unlocks the next one (if it exists)
            int nextLevel = level + 1;
            if (nextLevel > SaveSystem.CurrentSave.Level && Application.CanStreamedLevelBeLoaded($"Level_{nextLevel}"))
            {
                SaveSystem.CurrentSave.Level = nextLevel;
            }
            Sender.SendParams("PlayerWon");
        }
    }

}
