using UnityEngine;
using System.Collections;

public class BallManager : MonoBehaviour
{
    private Coroutine autoSaveRoutine;
    private Vector3 savedPos;
    private GameObject ball;
    [SerializeField] private GameObject m_spawnedBall;
    [SerializeField] LayerMask m_layer;
    void Awake()
    {
        Application.targetFrameRate = 60;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }
    private void Start()
    {
        ball = GameObject.FindWithTag("Player");
        savedPos = ball.transform.localPosition;
        // Start autosave once
        autoSaveRoutine = StartCoroutine(BallAutoSave());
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
        if (ball == null && autoSaveRoutine != null)
        {
            StopCoroutine(autoSaveRoutine);
            autoSaveRoutine = null;

            StartCoroutine(BallSpawn());
        }
    }

    // ----------------- AUTO SAVE -----------------
    private IEnumerator BallAutoSave()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f);

            if (ball != null)
            {


                if (Physics.Raycast(ball.transform.position, Vector3.down, 1f, m_layer))
                {

                    savedPos = ball.transform.localPosition;
                    Debug.Log("Saved Position: " + savedPos);
                }
            }
        }
    }

    // ----------------- SPAWN -----------------
    private IEnumerator BallSpawn()
    {
        Debug.Log("Ball is inactive → Respawning in 3 sec");

        yield return new WaitForSeconds(3f);

        ball = Instantiate(m_spawnedBall);
        ball.transform.SetParent(transform);
        ball.transform.localPosition = savedPos;
        Sender.SendParams("BallSpawned");
        Debug.Log("Spawned Position: " + savedPos);

        // restart autosave after spawn
        autoSaveRoutine = StartCoroutine(BallAutoSave());
    }
}
