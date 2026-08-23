using UnityEngine;
using UnityEngine.UI;

public class LevelLoader : MonoBehaviour
{
    [SerializeField] private GameObject[] m_allLevelBtn;
    [SerializeField] private Image[] m_levelImages;
    [SerializeField] private GameObject[] m_lockImages;

    private int m_level;

    private void Start()
    {
        m_level = SaveSystem.CurrentSave.Level;
        SetLevelLockState();
    }

    private void SetLevelLockState()
    {
        for (int i = 0; i < m_allLevelBtn.Length; i++)
        {
            int levelNumber = i + 1;

            bool unlocked = levelNumber <= m_level;

            // Button interactability
            Button button = m_allLevelBtn[i].GetComponent<Button>();
            button.interactable = unlocked;

            // Level image
            if (i < m_levelImages.Length)
            {
                m_levelImages[i].gameObject.SetActive(unlocked);
            }

            // Lock image
            if (i < m_lockImages.Length)
            {
                m_lockImages[i].SetActive(!unlocked);
            }
        }
    }

    public void LoadLevel(int level)
    {
        if (level > SaveSystem.CurrentSave.Level)
        {
            Debug.Log("Level " + level + " is locked!");
            return;
        }
        PersistentSceneLoader.Instance.LoadSingleScene($"Level_{level}");
        PersistentSceneLoader.Instance.LoadAdditiveScene("GameUI");
    }
}