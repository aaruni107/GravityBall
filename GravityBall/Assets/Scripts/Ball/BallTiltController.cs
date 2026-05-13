using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallTiltController : MonoBehaviour, IObserver
{
     private FixedJoystick m_joystick;
    private Rigidbody rb;
    [SerializeField] private float m_speed;
    bool m_respawned = true;
    bool m_jumped = true;
    [SerializeField] private float m_maxVelocity = 6f;
    private Transform cam;
    private void OnEnable()
    {
        if (cam == null)
        {
            cam = Camera.main.transform;
        }
        cam.gameObject.GetComponent<CameraFollow>().SetTarget(transform);
        m_respawned = true;
        Sender.OnParamsEvent += OnObserved;
    }
    private void OnDisable()
    {
        m_respawned = false;
        Sender.OnParamsEvent -= OnObserved;
    }
    private void Start()
    {
        m_joystick = FindFirstObjectByType<FixedJoystick>();
        rb = GetComponent<Rigidbody>();

    }


    private void FixedUpdate()
    {
        if (m_joystick == null || !m_respawned || !m_jumped)
            return;

        Vector2 input = new Vector2(m_joystick.Horizontal, m_joystick.Vertical);
        Vector3 vel = rb.linearVelocity;

        if (input.sqrMagnitude < 0.001f)
        {
            rb.linearVelocity = new Vector3(0f, vel.y, 0f);
            return;
        }

        // Camera-relative direction
        Vector3 camForward = cam.forward;
        Vector3 camRight = cam.right;
        camForward.y = 0f;
        camRight.y = 0f;

        Vector3 moveDir = (camForward.normalized * input.y +
                           camRight.normalized * input.x).normalized;

        // 🔥 Kill opposite momentum instantly
        Vector3 flatVel = new Vector3(vel.x, 0f, vel.z);
        if (Vector3.Dot(flatVel, moveDir) < 0f)
        {
            flatVel = Vector3.zero;
        }

        // Apply force
        rb.linearVelocity = new Vector3(flatVel.x, vel.y, flatVel.z);
        rb.AddForce(moveDir * m_speed, ForceMode.Acceleration);

        // Clamp max velocity
        flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (flatVel.magnitude > m_maxVelocity)
        {
            flatVel = flatVel.normalized * m_maxVelocity;
            rb.linearVelocity = new Vector3(flatVel.x, rb.linearVelocity.y, flatVel.z);
        }
    }





    public void OnObserved(params object[] a_Obj)
    {
        string cmd = (string)a_Obj[0];
        if (cmd.Equals("BallSpawned"))
        {
            m_respawned = true;
        }
        if (cmd.Equals("CanJump"))
        {
            m_jumped = (bool)a_Obj[1];
        }
    }
}
