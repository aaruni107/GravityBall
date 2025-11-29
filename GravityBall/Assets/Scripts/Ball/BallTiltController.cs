using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallTiltController : MonoBehaviour, IObserver
{
    [SerializeField] private FixedJoystick m_joystick;
    private Rigidbody rb;
    [SerializeField] private float m_speed;
    bool m_respawned = true;
    private void OnEnable()
    {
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
    private void Update()
    {
        if (m_joystick != null && m_respawned)
        {
            Vector3 direction = Vector3.forward * m_joystick.Vertical + Vector3.right * m_joystick.Horizontal;
            rb.AddForce(direction * m_speed * Time.fixedDeltaTime, ForceMode.VelocityChange);
        }
    }


    public void OnObserved(params object[] a_Obj)
    {
        string cmd = (string)a_Obj[0];
        if (cmd.Equals("BallSpawned"))
        {
            m_respawned = true;
        }
    }
}
