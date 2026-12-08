using UnityEngine;

public class playerStats : MonoBehaviour
{
    public float health;
    public float damage;

    private void Update()
    {
        if (health <= 0)
            Destroy(gameObject);
    }
}
