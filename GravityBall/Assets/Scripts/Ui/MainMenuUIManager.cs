using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUIManager : MonoBehaviour
{
    private int m_coin;
    [SerializeField] private TMP_Text m_coinText;
    [SerializeField] private Slider m_SensySlider;
    private void Start()
    {
     
        m_coin = SaveSystem.CurrentSave.Coins;
        m_coinText.text = m_coin.ToString();
    }
    public void OpenMenu(GameObject a_menu)
    {
        UIManager.Instance.Push(a_menu);
    }
    public void OnSensySliderValueCange()
    {
       SaveSystem.CurrentSave.CameraSensy= m_SensySlider.value;
    }
  
}
