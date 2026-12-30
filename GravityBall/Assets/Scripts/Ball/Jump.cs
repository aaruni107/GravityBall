using System;
using UnityEngine;

public class Jump : MonoBehaviour, IObserver
{
    [SerializeField] private float m_jumpMultiplier;
    private Rigidbody m_rb;
    bool m_canJump;
    private void Start()
    {
        m_rb = GetComponent<Rigidbody>();
    }
    private void OnEnable()
    {
        Sender.OnParamsEvent += OnObserved;
    }
    private void OnDisable()
    {
        Sender.OnParamsEvent -= OnObserved;
    }



    public void OnObserved(params object[] args)
    {
        string msg = args[0].ToString();
        if (msg.Equals("JumpPressed"))
        {
            if (m_canJump)
            {
                m_rb.AddForce(Vector3.up * m_jumpMultiplier, ForceMode.Impulse);
                m_canJump=false;
                Sender.SendParams("Jumped");
                Debug.Log("Jumped");
            }
            
        }
        else if (msg.Equals("CanJump"))
        {
            m_canJump = (bool)args[1];
            Debug.Log("CanJump" + m_canJump);
        }
    }
}
