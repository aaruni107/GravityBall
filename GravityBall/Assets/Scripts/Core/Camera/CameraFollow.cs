using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Smooth third-person camera with:
/// - Orbit
/// - Collision avoidance
/// - Slider zoom
/// - Multitouch support
/// - Adjustable sensitivity
/// - Saved sensitivity
/// </summary>
public class CameraFollow : MonoBehaviour, IObserver
{
    [Header("Target")]
    public Transform target;
    public Vector3 targetOffset = Vector3.up * 0.5f;

    [Header("Orbit & Angles")]
    public float defaultDistance = 6f;
    public float minDistance = 2f;
    public float maxDistance = 12f;
    public float pitch = 20f;
    public float yaw = 0f;

    [Header("Smoothing")]
    public float positionSmoothTime = 0.12f;
    public float rotationSmoothTime = 0.08f;
    public float distanceSmoothTime = 0.12f;

    [Header("Controls")]
    public bool allowOrbit = true;
    public float orbitSpeed = 120f;

    [Range(0.1f, 5f)]
    public float sensitivity = 1f;

    public bool invertY = false;

    [Header("Zoom (Slider)")]
    [SerializeField] private Slider zoomSlider;

    [Header("Collision")]
    public LayerMask collisionMask = ~0;
    public float collisionRadius = 0.3f;
    public float collisionOffset = 0.2f;

    // Internals
    float currentDistance;
    float distanceVelocity;
    Vector3 currentVelocity;
    Quaternion currentRotation;

    void Start()
    {
        sensitivity = SaveSystem.CurrentSave.CameraSensy;

        currentDistance = defaultDistance;
        currentRotation = Quaternion.Euler(pitch, yaw, 0f);

        if (zoomSlider != null)
        {
            zoomSlider.value =
                Mathf.InverseLerp(
                    minDistance,
                    maxDistance,
                    currentDistance
                );
        }

        if (target == null)
            Debug.LogWarning("[CameraFollow] Target is not assigned.");
    }

    private void OnEnable()
    {
        Sender.OnParamsEvent += OnObserved;
    }

    private void OnDestroy()
    {
        Sender.OnParamsEvent -= OnObserved;
    }

    void LateUpdate()
    {
        if (target == null) return;

        HandleInput();
        HandleSliderZoom();

        Quaternion desiredRotation =
            Quaternion.Euler(pitch, yaw, 0f);

        currentRotation = Quaternion.Lerp(
            currentRotation,
            desiredRotation,
            Mathf.Clamp01(Time.deltaTime / rotationSmoothTime)
        );

        Vector3 lookPoint = target.position + targetOffset;

        Vector3 localOffset =
            currentRotation * (Vector3.back * currentDistance);

        Vector3 desiredPos = lookPoint + localOffset;

        Vector3 direction =
            (desiredPos - lookPoint).normalized;

        float maxDist =
            Vector3.Distance(desiredPos, lookPoint);

        float correctedDistance = currentDistance;

        // Collision
        if (Physics.SphereCast(
            lookPoint,
            collisionRadius,
            direction,
            out RaycastHit hit,
            maxDist,
            collisionMask,
            QueryTriggerInteraction.Ignore))
        {
            float hitDist = hit.distance - collisionOffset;

            correctedDistance = Mathf.Clamp(
                hitDist,
                minDistance,
                currentDistance
            );
        }

        Vector3 correctedLocalOffset =
            currentRotation * (Vector3.back * correctedDistance);

        Vector3 correctedDesiredPos =
            lookPoint + correctedLocalOffset;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            correctedDesiredPos,
            ref currentVelocity,
            positionSmoothTime
        );

        Quaternion lookRot =
            Quaternion.LookRotation(
                lookPoint - transform.position,
                Vector3.up
            );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            lookRot,
            Mathf.Clamp01(Time.deltaTime / rotationSmoothTime)
        );
    }

    void HandleInput()
    {
        if (!allowOrbit) return;

        float dx = 0f;
        float dy = 0f;

#if UNITY_EDITOR || UNITY_STANDALONE

        if (Input.GetMouseButton(1))
        {
            dx = Input.GetAxis("Mouse X");
            dy = Input.GetAxis("Mouse Y");
        }

#else

        // MULTITOUCH SUPPORT
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);

            // Ignore UI touches
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject(t.fingerId))
                continue;

            // Orbit only on right side
            if (t.position.x > Screen.width * 0.5f)
            {
                if (t.phase == TouchPhase.Moved)
                {
                    dx = t.deltaPosition.x / Screen.dpi;
                    dy = t.deltaPosition.y / Screen.dpi;

                    break;
                }
            }
        }

#endif

        if (Mathf.Abs(dx) > 0.0001f ||
            Mathf.Abs(dy) > 0.0001f)
        {
            float signY = invertY ? 1f : -1f;

            yaw += dx * orbitSpeed * sensitivity;

            pitch +=
                dy *
                signY *
                orbitSpeed *
                sensitivity;

            pitch = Mathf.Clamp(pitch, -10f, 80f);
        }
    }

    void HandleSliderZoom()
    {
        if (zoomSlider == null) return;

        float targetDistance =
            Mathf.Lerp(
                minDistance,
                maxDistance,
                zoomSlider.value
            );

        currentDistance = Mathf.SmoothDamp(
            currentDistance,
            targetDistance,
            ref distanceVelocity,
            distanceSmoothTime
        );
    }

    // Observer callback
    public void OnObserved(params object[] args)
    {
        string cmd = args[0].ToString();

        if (cmd == "BallSpawned")
        {
            GameObject player =
                GameObject.FindWithTag("Player");

            if (player != null)
                target = player.transform;
        }
        if (cmd == "CameraSensyChange")
        {
            sensitivity = (float)args[1];
            Debug.Log("Sensy: " + sensitivity);
        }
        if (cmd == "ZoomSlider")
        {
            zoomSlider = (Slider)args[1];
        }
    }

    // Public helpers
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    public void ResetToDefaultDistance()
    {
        currentDistance = defaultDistance;
    }
}