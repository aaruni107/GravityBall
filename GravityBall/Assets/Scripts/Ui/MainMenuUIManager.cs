using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUIManager : MonoBehaviour, IObserver
{
    private int m_coin;
    [SerializeField] private TMP_Text m_coinText;
    [SerializeField] private TMP_Text m_ballPanelCoinText;
    [SerializeField] private Slider m_SensySlider;
    private void Start()
    {
        Sender.OnParamsEvent += OnObserved;
        SetCoinText();

        // Show the saved setting without saving it again
        m_SensySlider.SetValueWithoutNotify(SaveSystem.CurrentSave.CameraSensy);
    }
    private void OnDestroy()
    {
        Sender.OnParamsEvent -= OnObserved;
    }
    public void OnObserved(params object[] args)
    {
        if (args[0].ToString() == "CoinsChanged")
        {
            SetCoinText();
        }
    }
    private void SetCoinText()
    {
        m_coin = SaveSystem.CurrentSave.Coins;
        m_coinText.text = m_coin.ToString();
        m_ballPanelCoinText.text = m_coin.ToString();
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
