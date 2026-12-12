using UnityEngine;

public class projectileScript : MonoBehaviour
{
    public playerStats playerStats;
    public Transform player;

    private void Start()
    {
        player = GameObject.Find("Player").transform;
        playerStats = player.GetComponent<playerStats>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            playerStats.health -= 10;
            Destroy(gameObject);
        }
      //  else if (collision.gameObject.tag == "Object")
       // {
       //     Destroy(gameObject);
        //}
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
            playerStats.health -= 10;
    }
}
