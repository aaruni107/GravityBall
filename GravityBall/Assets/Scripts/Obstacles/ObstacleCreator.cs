using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class ObstacleCreator : MonoBehaviour, IObserver
{
    [SerializeField] private GameObject[] m_Bombs;
    [SerializeField] private GameObject[] m_FakePlatform;
    [SerializeField] private Material m_glowMat,m_oldmat;
    private int m_randomIndex;
    private int FirstNum;
    private int SecondNum;

    private int MiddleIndex => m_FakePlatform.Length / 2;

    public void OnObserved(params object[] args)
    {
        Debug.Log("On Observed Called");
        string cmd = args[0].ToString();

        if (cmd == "BallSpawned")
        {
            SetupBombAndFakePlatforms();
            AddPlatformSpawners();
        }

        if (cmd == "RespawnBall")
        {
            CleanupFakeAndBomb();
            RemovePlatformSpawners();
        }
    }

    private void Start()
    {
        SetupBombAndFakePlatforms();
        AddPlatformSpawners();
        Sender.OnParamsEvent += OnObserved;
    }

    private void OnDestroy()
    {
        Sender.OnParamsEvent -= OnObserved;
    }

    // -------------------- CORE LOGIC --------------------

    private void SetupBombAndFakePlatforms()
    {
        m_randomIndex = Random.Range(0, m_Bombs.Length);
        m_Bombs[m_randomIndex].AddComponent<BombObstacle>().Activate();
        m_Bombs[m_randomIndex].GetComponent<Renderer>().material = m_glowMat;
        StartCoroutine(UseGlow(m_Bombs[m_randomIndex].GetComponent<Renderer>().material));

        GetTwoDifferentRandomNumbers(0, m_FakePlatform.Length, out FirstNum, out SecondNum);

        m_FakePlatform[FirstNum].AddComponent<FakePlatform>();
        m_FakePlatform[SecondNum].AddComponent<FakePlatform>();
        m_FakePlatform[FirstNum].GetComponent<Renderer>().material = m_glowMat;
        m_FakePlatform[SecondNum].GetComponent<Renderer>().material = m_glowMat;

        StartCoroutine(UseGlow(m_FakePlatform[FirstNum].GetComponent<Renderer>().material));
        StartCoroutine(UseGlow(m_FakePlatform[SecondNum].GetComponent<Renderer>().material));

    }

    private void CleanupFakeAndBomb()
    {
        m_Bombs[m_randomIndex].GetComponent<BombObstacle>().Deactivate();
        m_Bombs[m_randomIndex].GetComponent<Renderer>().material = m_oldmat;
        Destroy(m_Bombs[m_randomIndex].GetComponent<BombObstacle>());

        m_FakePlatform[FirstNum].GetComponent<Renderer>().material= m_oldmat;
        m_FakePlatform[SecondNum].GetComponent<Renderer>().material= m_oldmat;
        Destroy(m_FakePlatform[FirstNum].GetComponent<FakePlatform>());
        Destroy(m_FakePlatform[SecondNum].GetComponent<FakePlatform>());
    }

    private void AddPlatformSpawners()
    {
        for (int i = 0; i < m_FakePlatform.Length; i++)
        {
            if (i == MiddleIndex)
                continue;

            if (i == FirstNum || i == SecondNum)
                continue;

            if (!m_FakePlatform[i].TryGetComponent<FakePlatform>(out _) &&
                !m_FakePlatform[i].TryGetComponent<PlatformSpawner>(out _))
            {
                m_FakePlatform[i].AddComponent<PlatformSpawner>();
            }
        }
    }

    private void RemovePlatformSpawners()
    {
        for (int i = 0; i < m_FakePlatform.Length; i++)
        {
            if (i == MiddleIndex)
                continue;

            if (i == FirstNum || i == SecondNum)
                continue;

            if (m_FakePlatform[i].TryGetComponent<PlatformSpawner>(out var spawner))
            {
                Destroy(spawner);
            }
        }
    }

    // -------------------- UTIL --------------------

    public void GetTwoDifferentRandomNumbers(int min, int max, out int first, out int second)
    {
        if (max - min < 2)
        {
            Debug.LogError("Range must contain at least two different values");
            first = second = min;
            return;
        }

        first = Random.Range(min, max);

        second = Random.Range(min, max - 1);
        if (second >= first)
            second++;
    }
    IEnumerator UseGlow(Material mat)
    {
        float time = 0f;

        while (true)
        {
            time += Time.deltaTime * 4f;

            float glow = Mathf.Lerp(
                0.2f,
                0.5f,
                (Mathf.Sin(time) + 1f) * 0.5f
            );

            mat.SetFloat("_GlowAmount", glow);

            yield return null;
        }
    }
}
