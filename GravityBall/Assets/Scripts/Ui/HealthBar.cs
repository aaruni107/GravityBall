using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour, IObserver
{

    public Image m_heathImage;
    public void OnObserved(params object[] args)
    {
        string cmd = args[0].ToString();
       if(cmd== "RespawnBall")
        {
            Debug.Log("Health: " + GameManager.instance.m_healthBar);
            m_heathImage.fillAmount = (float)(GameManager.instance.m_healthBar / 3f);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Sender.OnParamsEvent += OnObserved;
        m_heathImage= GetComponent<Image>();
    }

    // Update is called once per frame
    void OnDestroy()
    {
        Sender.OnParamsEvent -= OnObserved;
    }
}
