using UnityEngine;
using UnityEngine.SceneManagement;
public class finaldoor : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public DialogueTrigger door;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(door.finish){
            SceneManager.LoadScene("Boss Fight");
        }
    }
}
