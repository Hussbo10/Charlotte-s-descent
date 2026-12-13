using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class playerStats : MonoBehaviour
{
    public float health;
    public float max_health;
    public float damage;

    public Slider health_bar;

    public string gameover = "GameOver";

    private void Start(){
        
    }

    private void Update()
    {
        health_bar.value = health;
        if (health <= 0){
            //Destroy(gameObject);
            SceneManager.LoadScene(gameover);
        }
          
    }
}
