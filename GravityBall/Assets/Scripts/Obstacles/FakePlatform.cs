using UnityEngine;

public class FakePlatform : Obstacle
{
    private Collider m_collider;
    private string m_originalTag;

    private void OnEnable()
    {
        type = "FakePlatform";
        m_originalTag = gameObject.tag;
        gameObject.tag = "Obstacle";
        m_collider = GetComponent<Collider>();
        if (m_collider != null)
            m_collider.enabled = false;
    }

    // Also runs when the component is destroyed, making the platform solid again
    private void OnDisable()
    {
        gameObject.tag = m_originalTag;
        if (m_collider != null)
            m_collider.enabled = true;
    }
}
