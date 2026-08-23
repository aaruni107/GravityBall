using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int m_healthBar;
    public bool m_win;
    public int m_coin=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instance = this;
     
        Sender.OnParamsEvent += OnObserved;
    }
    private void OnDestroy()
    {
        Sender.OnParamsEvent -= OnObserved;
    }

    public void OnObserved(params object[] args)
    {
        string cmd = args[0].ToString();
        if (cmd == "RespawnBall")
        {
            m_healthBar = (int)args[2];
            if (m_healthBar == 0)
            {
                Sender.SendParams("GameEnd");
                GameManager.instance.m_coin = 0;
                SaveSystem.CurrentSave.Coins += m_coin;
            }
        }
    }
    public void UpdateSaveCoin()
    {
        SaveSystem.CurrentSave.Coins = m_coin;
    }
}
