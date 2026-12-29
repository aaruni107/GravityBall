using System.Collections;
using UnityEngine;

public class BallController : MonoBehaviour, IObserver
{
    private Coroutine autoSaveRoutine;
    private Vector3 savedPos;
    private GameObject ball;
    private GameObject m_spawnedBall;
    [SerializeField] private GameObject m_bombParticle;
    [SerializeField] LayerMask m_layer;
    public int m_repawnCount = 3;
    void Awake()
    {
        Application.targetFrameRate = 60;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }
    private void Start()
    {
        Sender.OnParamsEvent += OnObserved;
        m_spawnedBall = Resources.Load<GameObject>($"Balls/{SaveSystem.CurrentSave.SavedBall}");

        savedPos = transform.position;
        ball = CreateBall(savedPos);
        // Start autosave once
        if (ball != null)
            autoSaveRoutine = StartCoroutine(BallAutoSave());
    }
    private void OnDestroy()
    {
        Sender.OnParamsEvent -= OnObserved;
    }
    private void Update()
    {
        if (ball != null)
        {
            Debug.DrawRay(ball.transform.position, Vector3.down, Color.red, 0.1f, false);
            RaycastHit hit;
            if (Physics.Raycast(ball.transform.position, Vector3.down, out hit, 1.2f))
            {
                Debug.Log("Hit: " + hit.collider.name + " | Tag: " + hit.collider.tag);
                if (hit.collider.gameObject.tag == "Ground")
                {
                    Sender.SendParams("CanJump", true);
                }

            }
            else
            {
                Sender.SendParams("CanJump", false);
            }

        }


        // If ball is deactivated & no spawn routine running
        if (ball == null && autoSaveRoutine != null && m_repawnCount != 0)
        {
            StopCoroutine(autoSaveRoutine);
            autoSaveRoutine = null;

            StartCoroutine(BallSpawn());
        }
    }

    // ----------------- AUTO SAVE -----------------
    private IEnumerator BallAutoSave()
    {
        if (ball != null)
        {
            while (true)
            {
                yield return new WaitForSeconds(5f);

                // Ball was destroyed while waiting (e.g. last life lost)
                if (ball == null)
                    yield break;

                RaycastHit hit;
                if (Physics.Raycast(ball.transform.position, Vector3.down, out hit, 1.2f))
                {
                    if (ball != null)
                    {


                        if (Physics.Raycast(ball.transform.position, Vector3.down, 1.2f, m_layer))
                        {
                            if (hit.collider.gameObject.tag == "Ground")
                            {
                                savedPos = ball.transform.localPosition;
                                Debug.Log("Saved Position: " + savedPos);
                            }

                        }
                    }
                }
            }
        }
    }

    // ----------------- SPAWN -----------------
    // Created directly in place: moving a ball right after creating it is ignored
    // when its Rigidbody uses interpolation (Spike Ball)
    private GameObject CreateBall(Vector3 localPosition)
    {
        return Instantiate(m_spawnedBall, transform.TransformPoint(localPosition), transform.rotation, transform);
    }

    private IEnumerator BallSpawn()
    {
        Debug.Log("Ball is inactive → Respawning in 3 sec");

        yield return new WaitForSeconds(3f);

        ball = CreateBall(savedPos);
        Sender.SendParams("BallSpawned");
        Debug.Log("Spawned Position: " + savedPos);

        // restart autosave after spawn
        autoSaveRoutine = StartCoroutine(BallAutoSave());
    }

    public void OnObserved(params object[] args)
    {
        string cmd = args[0].ToString();
        if (cmd == "RespawnBall")
        {
            string type = args[1].ToString();
            if (type == "Bomb")
            {
                GameObject spawedParticle = Instantiate(m_bombParticle, ball.transform.position, Quaternion.identity);
                Destroy(spawedParticle, 2f);
            }
            if (type == "FakePlatform")
            {
                GameObject spawedParticle = Instantiate(m_bombParticle, ball.transform.position, Quaternion.identity);
                Destroy(spawedParticle, 2f);
            }
        }
    }
}
