using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallTiltController : MonoBehaviour
{
    [Header("Movement")]
    public float Speed = 20f;
    public float MaxSpeed = 8f;

    [Header("Options")]
    public bool UseGyroIfAvailable = false;
    public Transform CameraTransform;
    public bool EnableTapToCalibrate = true;

    private Rigidbody rb;
    private Vector3 calibrateOffset = Vector3.zero;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        if (UseGyroIfAvailable && SystemInfo.supportsGyroscope)
        {
            Input.gyro.enabled = true;
        }

        if (CameraTransform == null && Camera.main != null)
            CameraTransform = Camera.main.transform;

        // Optional: auto‑calibrate once at start
        Calibrate();
    }

    void Update()
    {
        // Use one tap (or button) to calibrate instead of always calibrating
        if (EnableTapToCalibrate && Input.GetMouseButtonDown(0))
        {
            Calibrate();
        }
    }

    void FixedUpdate()
    {
        // Read device input and subtract calibration offset
        Vector3 rawAccel = ReadDeviceAcceleration();
        Vector3 moveInput = rawAccel - calibrateOffset;

        Vector3 move = BuildWorldMoveVector(moveInput);

        if (move.sqrMagnitude > 0.0001f)
        {
            Vector3 planarForce = new Vector3(move.x, 0f, move.z) * Speed;
            rb.AddForce(planarForce, ForceMode.Acceleration);
        }

        // Limit speed in XZ plane
        Vector3 planarVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (planarVelocity.magnitude > MaxSpeed)
        {
            Vector3 limited = planarVelocity.normalized * MaxSpeed;
            rb.linearVelocity = new Vector3(limited.x, rb.linearVelocity.y, limited.z);
        }
    }

    Vector3 ReadDeviceAcceleration()
    {
//#if UNITY_EDITOR
//        // Keyboard controls when testing in Editor
//        float hx = Input.GetAxis("Horizontal");
//        float hz = Input.GetAxis("Vertical");
//        return new Vector3(hx, hz, 0f);
//#else
        if (UseGyroIfAvailable && SystemInfo.supportsGyroscope)
        {
            // Convert gyro attitude to a gravity vector
            Quaternion q = Input.gyro.attitude;
            Quaternion gyroQuat = new Quaternion(q.x, q.y, -q.z, -q.w);

            // Project device “down” onto X/Y plane for movement
            Vector3 gravity = gyroQuat * Vector3.down;
            // Use X for horizontal, Z for vertical movement on the ground plane
            return new Vector3(gravity.x, gravity.z, 0f);
        }
        else
        {
            // Use accelerometer directly (landscape assumed)
            Vector3 a = Input.acceleration;  // (-1..1)
            // Map to X/Z plane: tweak signs if movement is inverted
            return new Vector3(a.x, a.y, 0f);
        }
//#endif
    }

    Vector3 BuildWorldMoveVector(Vector3 deviceAccel)
    {
        // deviceAccel.x = left/right, deviceAccel.y = forward/back
        Vector3 devicePlanar = new Vector3(deviceAccel.x, 0f, deviceAccel.y);

        if (CameraTransform == null)
            return devicePlanar;

        Vector3 camForward = CameraTransform.forward;
        camForward.y = 0f;
        camForward.Normalize();

        Vector3 camRight = CameraTransform.right;
        camRight.y = 0f;
        camRight.Normalize();

        // Convert from device local axes into world aligned with camera
        return camRight * devicePlanar.x + camForward * devicePlanar.z;
    }

    public void Calibrate()
    {
        calibrateOffset = ReadDeviceAcceleration();
        Debug.Log("[BallTiltController] Calibrated. Offset = " + calibrateOffset);
    }

    public void ResetCalibration()
    {
        calibrateOffset = Vector3.zero;
        Debug.Log("[BallTiltController] Calibration reset.");
    }
}
