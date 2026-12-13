using NUnit.Framework.Constraints;
using UnityEngine;

public class Shooting : MonoBehaviour
{
    [SerializeField] private AudioClip shootSoundClip;

    private AudioSource audioSource;

    public KeyCode shootKey;
    public Transform firePoint;
    public Transform orientation;
    public float shootRange;
    public float shootCooldown;
    private float shootTimer;
    private bool ableToShoot = true;

    public playerStats playerStats;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetKeyDown(shootKey) && ableToShoot)
        {
            Shoot();
            shootTimer = shootCooldown;
            ableToShoot = false;
        }

        if (shootTimer > 0)
            shootTimer -= Time.deltaTime;
        else
            ableToShoot = true;
    }

    public void Shoot() 
    {
        // Play sound effect
        audioSource.clip = shootSoundClip;
        audioSource.Play();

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
