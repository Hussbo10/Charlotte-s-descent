using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public string SceneName;
    public bool can_egg;
    

    private void OnTriggerEnter(Collider other)
    {
        float Randomize = Random.Range(0, 10);
        if (other.gameObject.tag == "Player"){
            if (Randomize == 5 && can_egg){
                SceneManager.LoadScene("eggroom");
            } else{
                SceneManager.LoadScene(SceneName);
            }
            
        }
        
            
    }
}
