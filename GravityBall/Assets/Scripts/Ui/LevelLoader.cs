using UnityEngine;
using UnityEngine.UI;

public class LevelLoader : MonoBehaviour
{
    [SerializeField] private GameObject[] m_allLevelBtn;
    private int m_level;
    private void Start()
    {
        m_level = SaveSystem.CurrentSave.Level;
        if (m_level < m_allLevelBtn.Length)
        {
            SetActiveLevel();
        }
           
    }
    void SetActiveLevel()
    {
        for (int i = 0; i < m_level; i++)
        {
            m_allLevelBtn[i].GetComponent<Button>().interactable = true;
        }
        for (int i = m_level; i < m_allLevelBtn.Length; i++)
        {
            m_allLevelBtn[i].GetComponent<Button>().interactable = false;
        }
    }
    
    public void LoadLevel(int level)
    {
        PersistentSceneLoader.Instance.LoadSingleScene($"Level_{level}");
        PersistentSceneLoader.Instance.LoadAdditiveScene("GameUI");
    }
}
