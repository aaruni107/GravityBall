using System.Collections;
using TMPro;
using UnityEngine;

public class BallSelector : MonoBehaviour, IObserver
{
    [SerializeField] private string m_ballName;
    [SerializeField] private int m_price;
    [SerializeField] private GameObject m_lock;
    [SerializeField] private TMP_Text m_priceText;
    [SerializeField] private GameObject m_inUseText;

    // First tap on a locked ball asks, second tap buys
    private bool m_askedToBuy;

    private void OnEnable()
    {
        Sender.OnParamsEvent += OnObserved;
        Refresh();
    }

    private void OnDisable()
    {
        Sender.OnParamsEvent -= OnObserved;
    }

    public void SetBallSaveFile()
    {
        SaveData save = SaveSystem.CurrentSave;

        if (save.IsBallUnlocked(m_ballName))
        {
            save.SavedBall = m_ballName;
            UIManager.Instance.Pop();
            return;
        }

        if (save.Coins < m_price)
        {
            Sender.SendParams("TooFewCoins");
            StopAllCoroutines();
            StartCoroutine(ShowCoinsNeeded(m_price - save.Coins));
            return;
        }

        if (!m_askedToBuy)
        {
            // Resets the question on any other ball
            Sender.SendParams("BallsChanged");
            m_askedToBuy = true;
            m_priceText.text = "Tap to buy";
            return;
        }

        if (save.TryBuyBall(m_ballName, m_price))
        {
            Sender.SendParams("BallBought");
            Sender.SendParams("CoinsChanged");
            Sender.SendParams("BallsChanged");
        }
    }

    public void OnObserved(params object[] args)
    {
        if (args[0].ToString() == "BallsChanged")
        {
            Refresh();
        }
    }

    private void Refresh()
    {
        SaveData save = SaveSystem.CurrentSave;

        StopAllCoroutines();
        m_askedToBuy = false;
        m_lock.SetActive(!save.IsBallUnlocked(m_ballName));
        m_inUseText.SetActive(save.SavedBall == m_ballName);
        m_priceText.text = $"{m_price} coins";
    }

    private IEnumerator ShowCoinsNeeded(int coins)
    {
        m_priceText.text = $"Need {coins} more";
        yield return new WaitForSecondsRealtime(1.5f);
        m_priceText.text = $"{m_price} coins";
    }
}
