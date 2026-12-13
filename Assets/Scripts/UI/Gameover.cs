using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Gameover : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Image picture;
    public string SceneName;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Color tempColor = picture.color;

        if (tempColor.a < 1f){
            tempColor.a += 0.01f;
        }
        Debug.Log(tempColor.a);
        picture.color = tempColor;

        if(Input.GetKeyDown(KeyCode.E)){
            SceneManager.LoadScene(SceneName);
        }
    }
}
