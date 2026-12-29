using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    private GameObject m_spawnedPlatform;
    private Vector3 m_spawnPos;
    private void OnCollisionEnter(Collision collision)
    {
        // Only one pedestal per platform
        if (collision.gameObject.tag == "Player" && m_spawnedPlatform == null)
        {
            m_spawnPos  =  new Vector3(transform.position.x + 7f, transform.position.y, transform.position.z);
            GameObject platform = Resources.Load<GameObject>("Platform/Pedestal");
            if (platform != null)
            {
                m_spawnedPlatform = Instantiate(platform, m_spawnPos, Quaternion.identity);
            }
        }
    }
}
