using UnityEngine;
using UnityEngine.UI;

// The level buttons are built in the MainMenu scene by Tools > Rebuild Level Menu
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
        ScrollToCurrentLevel();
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

    // Opens the list at the newest unlocked level instead of always at the top
    private void ScrollToCurrentLevel()
    {
        ScrollRect scroll = GetComponentInChildren<ScrollRect>();
        if (scroll == null || m_allLevelBtn.Length == 0)
            return;

        Canvas.ForceUpdateCanvases();

        int current = Mathf.Clamp(m_level, 1, m_allLevelBtn.Length) - 1;
        RectTransform button = (RectTransform)m_allLevelBtn[current].transform;

        float viewHeight = scroll.viewport.rect.height;
        float hiddenHeight = scroll.content.rect.height - viewHeight;
        if (hiddenHeight <= 0f)
            return;

        float buttonDepth = -button.anchoredPosition.y;
        scroll.verticalNormalizedPosition = 1f - Mathf.Clamp01((buttonDepth - viewHeight * 0.5f) / hiddenHeight);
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
