using UnityEngine;
using System.Collections;
public class Ball : MonoBehaviour
{
    // Slower landings, like rolling over a bump, are silent
    private const float QuietLanding = 2.5f;
    private const float LoudLanding = 12f;

    private BallController m_ballController; 
    private void Start()
    {
        m_ballController = GetComponentInParent<BallController>();
        GameAudio.FollowBall(GetComponent<Rigidbody>());
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Obstacle")
        {
            
            string type = collision.gameObject.GetComponent<Obstacle>().Type;
            if (type == "Level")
            {

                m_ballController. m_repawnCount--;
                Sender.SendParams("RespawnBall", "Level", m_ballController.m_repawnCount);
               Destroy(gameObject);

            }
            if (type == "FakePlatform")
            {
                m_ballController.m_repawnCount--;
                Sender.SendParams("RespawnBall", "Platform", m_ballController.m_repawnCount);
               Destroy(gameObject);

            }
            if (type == "Bomb")
            {
                m_ballController.m_repawnCount--;
                Sender.SendParams("RespawnBall", "Bomb", m_ballController.m_repawnCount);
               Destroy(gameObject);

            }
        }
        else if (Mathf.Abs(collision.relativeVelocity.y) > QuietLanding)
        {
            Sender.SendParams("BallLanded", Mathf.Clamp01(Mathf.Abs(collision.relativeVelocity.y) / LoudLanding));
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Coin")
        {
            GameManager.instance.m_coin += 1;
            GameManager.instance.UpdateSaveCoin();
            GameUIManager.instance.SetCoinText();
            Sender.SendParams("CoinPicked");
            Destroy(other.gameObject);
        }
    }

}
