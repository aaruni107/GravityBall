using UnityEngine;
using System.Collections;
public class Ball : MonoBehaviour
{

   
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Obstacle")
        {
            string type = collision.gameObject.GetComponent<Obstacle>().Type;
            if (type == "Rock")
            {
                collision.gameObject.SetActive(false);
                gameObject.SetActive(false);

            }
        }
    }

   
}
