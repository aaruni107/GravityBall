using UnityEngine;
using UnityEngine.UI;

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
    // Degrees turned by a drag across the whole screen, at the lowest and
    // highest sensitivity setting
    public float slowestTurn = 60f;
    public float fastestTurn = 360f;

    [Range(0f, 1f)]
    public float sensitivity = 0.5f;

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

    // Drag in pixels, sent by CameraDragArea
    void Orbit(Vector2 drag)
    {
        if (!allowOrbit) return;

        float degreesPerPixel =
            Mathf.Lerp(slowestTurn, fastestTurn, sensitivity) / Screen.width;
        float signY = invertY ? 1f : -1f;

        yaw += drag.x * degreesPerPixel;
        pitch = Mathf.Clamp(
            pitch + drag.y * signY * degreesPerPixel, -10f, 80f);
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
        if (cmd == "CameraDrag")
        {
            Orbit((Vector2)args[1]);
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