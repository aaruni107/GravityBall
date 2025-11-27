using UnityEngine;

public class Obstacle : MonoBehaviour,IObstacle
{
    [SerializeField] private string type;
    public string Type => type;

}
