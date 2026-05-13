using UnityEngine;

public class BombObstacle : Obstacle
{
    public void Activate()
    {
        type = "Bomb";
        gameObject.tag = "Obstacle";
    }
    public void Deactivate()
    {
        gameObject.tag = "Ground";
    }
}
