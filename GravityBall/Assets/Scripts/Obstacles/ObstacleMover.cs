using UnityEngine;

public class ObstacleMover : MonoBehaviour
{
    [SerializeField] private Transform[] m_Points;
    [SerializeField] private float m_Speed = 5f;

    private int m_CurrentPoint = 0;

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        if (m_Points.Length == 0)
            return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            m_Points[m_CurrentPoint].position,
            m_Speed * Time.deltaTime
        );

        if (transform.position == m_Points[m_CurrentPoint].position)
        {
            m_CurrentPoint++;

            if (m_CurrentPoint >= m_Points.Length)
            {
                m_CurrentPoint = 0;
            }
        }
    }
}