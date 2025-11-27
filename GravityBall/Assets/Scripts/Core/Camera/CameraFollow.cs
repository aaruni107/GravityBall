using UnityEngine;

/// <summary>
/// Smooth third-person camera with optional orbit and collision avoidance.
/// Attach to Camera. Set Target to your ball transform.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    public Vector3 targetOffset = Vector3.up * 0.5f; // where camera looks relative to target

    [Header("Orbit & Angles")]
    public float defaultDistance = 6f;
    public float minDistance = 2f;
    public float maxDistance = 12f;
    public float pitch = 20f; // degrees above horizontal
    public float yaw = 0f;    // degrees around target

    [Header("Smoothing")]
    [Tooltip("Speed for damping camera position.")]
    public float positionSmoothTime = 0.12f;
    [Tooltip("Speed for damping rotation.")]
    public float rotationSmoothTime = 0.08f;
    [Tooltip("Speed for damping distance (zoom).")]
    public float distanceSmoothTime = 0.12f;

    [Header("Controls")]
    public bool allowOrbit = true;         // enable user orbit input
    public float orbitSpeed = 120f;        // degrees/sec for mouse/touch
    public bool invertY = false;

    [Header("Collision")]
    public LayerMask collisionMask = ~0;   // layers considered for clipping
    public float collisionRadius = 0.3f;   // spherecast radius
    public float collisionOffset = 0.2f;   // keep this far from obstacles

    // internals
    float currentDistance;
    float distanceVelocity;
    Vector3 currentVelocity = Vector3.zero;
    Vector3 rotationVelocity;
    Quaternion currentRotation;

    void Start()
    {
        currentDistance = defaultDistance;
        currentRotation = Quaternion.Euler(pitch, yaw, 0f);
        if (target == null)
            Debug.LogWarning("[SmoothFollowCamera] Target is not assigned.");
    }

    void LateUpdate()
    {
        if (target == null) return;

        HandleInput();
        UpdateDistance();
        Quaternion desiredRotation = Quaternion.Euler(pitch, yaw, 0f);
        // smooth rotation
        currentRotation = Quaternion.Lerp(currentRotation, desiredRotation, Mathf.Clamp01(Time.deltaTime / rotationSmoothTime));

        // compute desired camera position in world space
        Vector3 lookPoint = target.position + targetOffset;
        Vector3 localOffset = currentRotation * (Vector3.back * currentDistance); // camera behind target
        Vector3 desiredPos = lookPoint + localOffset;

        // collision check: spherecast from target towards desiredPos
        Vector3 direction = (desiredPos - lookPoint).normalized;
        float maxDist = Vector3.Distance(desiredPos, lookPoint);
        RaycastHit hit;
        float correctedDistance = currentDistance;

        if (Physics.SphereCast(lookPoint, collisionRadius, direction, out hit, maxDist, collisionMask, QueryTriggerInteraction.Ignore))
        {
            // place camera slightly before the hit point
            float hitDist = hit.distance - collisionOffset;
            correctedDistance = Mathf.Clamp(hitDist, minDistance, currentDistance);
        }

        // recompute final desired position with correctedDistance
        Vector3 correctedLocalOffset = currentRotation * (Vector3.back * correctedDistance);
        Vector3 correctedDesiredPos = lookPoint + correctedLocalOffset;

        // smooth position
        transform.position = Vector3.SmoothDamp(transform.position, correctedDesiredPos, ref currentVelocity, positionSmoothTime);

        // look at target smoothly
        Quaternion lookRot = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, Mathf.Clamp01(Time.deltaTime / rotationSmoothTime));
    }

    void HandleInput()
    {
        if (!allowOrbit) return;

        // Mouse (editor) or touch (mobile)
        float dx = 0f;
        float dy = 0f;

#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButton(1)) // right mouse to orbit
        {
            dx = Input.GetAxis("Mouse X");
            dy = Input.GetAxis("Mouse Y");
        }
        // optional scroll wheel zoom
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.0001f)
        {
            currentDistance = Mathf.Clamp(currentDistance - scroll * 5f, minDistance, maxDistance);
        }
#else
        // mobile: single-finger drag to orbit when touching and dragging
        if (Input.touchCount == 1)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Moved)
            {
                dx = t.deltaPosition.x / Screen.dpi; // normalize by DPI a bit
                dy = t.deltaPosition.y / Screen.dpi;
            }
        }
        // pinch to zoom
        if (Input.touchCount == 2)
        {
            Touch a = Input.GetTouch(0);
            Touch b = Input.GetTouch(1);
            Vector2 prevA = a.position - a.deltaPosition;
            Vector2 prevB = b.position - b.deltaPosition;
            float prevDist = Vector2.Distance(prevA, prevB);
            float curDist = Vector2.Distance(a.position, b.position);
            float pinch = (prevDist - curDist) * 0.01f; // tuning
            currentDistance = Mathf.Clamp(currentDistance + pinch, minDistance, maxDistance);
        }
#endif

        // apply orbit deltas
        if (Mathf.Abs(dx) > 0.0001f || Mathf.Abs(dy) > 0.0001f)
        {
            float signY = invertY ? 1f : -1f;
            yaw += dx * orbitSpeed * Time.deltaTime;
            pitch += (dy * signY) * orbitSpeed * Time.deltaTime;
            pitch = Mathf.Clamp(pitch, -10f, 80f); // limit pitch
        }
    }

    void UpdateDistance()
    {
        // smoothly approach currentDistance (if changed via input)
        currentDistance = Mathf.SmoothDamp(currentDistance, Mathf.Clamp(currentDistance, minDistance, maxDistance), ref distanceVelocity, distanceSmoothTime);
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
