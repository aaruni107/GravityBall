using System;
using UnityEngine;

public class Jump : MonoBehaviour
{
    [SerializeField] private float m_jumpMultiplier;
    private Rigidbody m_rb;

    private void Start()
    {
        m_rb = GetComponent<Rigidbody>();
    }
    private void OnEnable()
    {
        Sender._stringAction += HandleAction;
    }
    private void OnDisable()
    {
        Sender._stringAction -= HandleAction;
    }

    public void HandleAction(string msg)
    {
        if (msg.Equals("JumpPressed"))
        {
            m_rb.AddForce(Vector3.up * m_jumpMultiplier,ForceMode.Impulse);
        }
    }
}
