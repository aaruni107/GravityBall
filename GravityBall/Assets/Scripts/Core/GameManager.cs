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
                m_coin = 0;
            }
        }
    }
    // Called once per coin picked up; coins are banked immediately, win or lose
    public void UpdateSaveCoin()
    {
        SaveSystem.CurrentSave.Coins += 1;
    }
}
