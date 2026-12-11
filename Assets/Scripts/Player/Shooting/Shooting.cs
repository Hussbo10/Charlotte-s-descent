using NUnit.Framework.Constraints;
using UnityEngine;

public class Shooting : MonoBehaviour
{
    public KeyCode shootKey;
    public Transform firePoint;
    public Transform orientation;
    public float shootRange;
    public AudioSource gunshot;

    public playerStats playerStats;

    void Update()
    {
        if (Input.GetKeyDown(shootKey) && Time.timeScale == 1)
        {
            Shoot();
        }
    }

    public void Shoot() 
    {
        gunshot.Play();
        RaycastHit hit;
        if (Physics.Raycast(firePoint.transform.position, orientation.transform.forward, out hit, shootRange))
        {
            Debug.Log(hit.transform.name);

            Target target = hit.transform.GetComponent<Target>();
            if (target != null)
            {
                target.DealDamage(playerStats.damage);
            }
        }
    }
}
