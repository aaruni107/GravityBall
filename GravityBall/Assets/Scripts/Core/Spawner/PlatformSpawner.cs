using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    private GameObject m_platform;
    private Vector3 m_spawnPos;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            m_spawnPos  =  new Vector3(transform.position.x + 7f, transform.position.y, transform.position.z);
            m_platform = Resources.Load<GameObject>("Platform/Pedestal");
            if (m_platform != null) 
            {
                Instantiate(m_platform, m_spawnPos, Quaternion.identity);
            }
        }
    }
}
