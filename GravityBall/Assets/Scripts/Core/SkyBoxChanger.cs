using UnityEngine;

public class SkyBoxChanger : MonoBehaviour
{
    [SerializeField] private Material m_SkyBoxMaterial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RenderSettings.skybox = m_SkyBoxMaterial;
    }
}
