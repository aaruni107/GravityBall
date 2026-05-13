using UnityEngine;

public class FakePlatform : Obstacle ,IObserver
{
    private Collider m_meshRenderer;
    private void OnEnable()
    {
        type = "FakePlatform";
        gameObject.tag = "Obstacle";
        m_meshRenderer= gameObject.GetComponent<Collider>();
        Destroy(m_meshRenderer);

    }
    private void Start()
    {
        Sender.OnParamsEvent += OnObserved;
    }
    private void OnDestroy()
    {
        Sender.OnParamsEvent -= OnObserved;
    }
    public void OnObserved(params object[] args)
    {
        string cmd = args[0].ToString();
        if (cmd == "BallSpawned")
        {
            m_meshRenderer = gameObject.AddComponent<Collider>();
        }
    }
}
