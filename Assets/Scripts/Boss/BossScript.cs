using System.Collections;
using TreeEditor;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.Android;

public class BossScript : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform Player;
    public Transform Enemy;
    public Transform Fireball;

    public float fireballSpeed;
    public float Speed;
    private Vector3 SpawnPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = GameObject.Find("Player").transform;    
        SpawnPosition = transform.position;
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        StartCoroutine(ChooseAttack(2));
    }

     IEnumerator ChooseAttack(float waitTime) 
    {
        yield return new WaitForSeconds(waitTime);
        float Randomize = Random.Range(0, 4);

        if (Randomize < 2)
            ChargeAttack();
        else if (Randomize == 3)
            SummonAttack();
        else
            FireBallAttack();
        yield return null;
    }

    private void ChargeAttack() 
    {
        Debug.Log("Charging");
        float step = Speed * Time.deltaTime;
        agent.SetDestination(Player.position);
        StopAllCoroutines();
    }

    private void SummonAttack()
    {
        Instantiate(Enemy, SpawnPosition, Quaternion.identity);
        StopAllCoroutines();
    }

    private void FireBallAttack() 
    {
        Debug.Log("I CAST FIREBALL");
        Rigidbody rb = Instantiate(Fireball, new Vector3(transform.position.x, transform.position.y + 2f, transform.position.z), Quaternion.identity).GetComponent<Rigidbody>();
        rb.AddForce(transform.forward * fireballSpeed, ForceMode.Impulse);
        StopAllCoroutines();
    }
}
