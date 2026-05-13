using UnityEngine;

public class Obstacle : MonoBehaviour,IObstacle
{
    [SerializeField] protected string type;
    public string Type => type;

}
