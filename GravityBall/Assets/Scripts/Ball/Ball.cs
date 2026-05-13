using UnityEngine;
using System.Collections;
public class Ball : MonoBehaviour
{

    private BallController m_ballController; 
    private void Start()
    {
        m_ballController = GetComponentInParent<BallController>();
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
       
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Coin")
        {
            GameManager.instance.m_coin += 1;
            GameManager.instance.UpdateSaveCoin();
            GameUIManager.instance.SetCoinText();
            Destroy(other.gameObject);
        }
    }

}
