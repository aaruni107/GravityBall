using UnityEngine;
using UnityEngine.UI;

public class Settings : MonoBehaviour ,IObserver
{
    [SerializeField] private Slider m_slider;
    private float m_sensyValue;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
        m_sensyValue = SaveSystem.CurrentSave.CameraSensy;
        Sender.OnParamsEvent += OnObserved;
    }
    // Update is called once per frame
    void OnDestroy()
    {
        Sender.OnParamsEvent -= OnObserved;
    }
    public void SetCameraSensy()
    {
        m_slider.value = m_sensyValue;
    }
    public void ChangeCameraSensy(float value)
    {
        m_sensyValue = value;

        SaveSystem.CurrentSave.CameraSensy = m_sensyValue;

        Sender.SendParams("CameraSensyChange",m_sensyValue);
    }

    public void OnObserved(params object[] args)
    {
        string cmd= args[0].ToString();
       if(cmd == "SensySlider")
        {
            m_slider = (Slider)args[1];
            SetCameraSensy();
            m_slider.onValueChanged.AddListener(ChangeCameraSensy);
        }
    }
}
