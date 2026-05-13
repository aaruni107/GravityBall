using UnityEngine;

public class Initializer : MonoBehaviour
{
    
    void Start()
    {
        PersistentSceneLoader.Instance.LoadSingleScene("MainMenu");
    }

  
}
