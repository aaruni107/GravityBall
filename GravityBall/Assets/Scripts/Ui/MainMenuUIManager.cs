using TMPro;
using UnityEngine;

public class MainMenuUIManager : MonoBehaviour
{
    private int m_coin;
    [SerializeField] private TMP_Text m_coinText;
    private void Start()
    {
     
        m_coin = SaveSystem.CurrentSave.Coins;
        m_coinText.text = m_coin.ToString();
    }
    public void OpenMenu(GameObject a_menu)
    {
        UIManager.Instance.Push(a_menu);
    }
  
}
