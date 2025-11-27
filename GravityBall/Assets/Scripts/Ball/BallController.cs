using UnityEngine;
using System.Collections;

public class BallManager : MonoBehaviour
{
    private Coroutine autoSaveRoutine;
    private Vector3 savedPos;
    private GameObject ball;

    private void Start()
    {
        ball = GameObject.FindWithTag("Player");

        // Start autosave once
        autoSaveRoutine = StartCoroutine(BallAutoSave());
    }

    private void Update()
    {
        // If ball is deactivated & no spawn routine running
        if (!ball.activeSelf && autoSaveRoutine != null)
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

            if (ball.activeSelf)
            {
                savedPos = ball.transform.position;
                Debug.Log("Saved Position: " + savedPos);
            }
        }
    }

    // ----------------- SPAWN -----------------
    private IEnumerator BallSpawn()
    {
        Debug.Log("Ball is inactive → Respawning in 3 sec");

        yield return new WaitForSeconds(3f);

        ball.transform.position = savedPos;
        ball.SetActive(true);

        Debug.Log("Spawned Position: " + savedPos);

        // restart autosave after spawn
        autoSaveRoutine = StartCoroutine(BallAutoSave());
    }
}
