using UnityEngine;
using UnityEngine.SceneManagement;
public class Target : MonoBehaviour
{
    public float Health;
    public bool is_boss;
    public void DealDamage(float damage)
    {
        if (Health > 0){
            Health -= damage;
        }else{
            if(is_boss){
                //end sequence
                SceneManager.LoadScene("TheEnd");
            } else {
                Destroy(gameObject);
            }

        }
    }
}
