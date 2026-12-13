using NUnit.Framework.Constraints;
using System.Collections;
using UnityEngine;

public class Shooting : MonoBehaviour
{
    [SerializeField] private AudioClip shootSoundClip;

    private AudioSource audioSource;

    Animator gunAnim;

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
        gunAnim = GetComponentInChildren<Animator>();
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

        StartCoroutine(Resetanimation());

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

    IEnumerator Resetanimation() 
    {
        // Play animation
        gunAnim.SetBool("Shoot", true);

        yield return new WaitForSeconds(1.5f);

        gunAnim.SetBool("Shoot", false);

        yield return null;
    }
}
