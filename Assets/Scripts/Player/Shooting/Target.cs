using UnityEngine;

public class Target : MonoBehaviour
{
    public float Health;
    public void DealDamage(float damage)
    {
        if (Health > 0)
            Health -= damage;
        else
            Destroy(gameObject);

    }
}
