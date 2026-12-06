using UnityEngine;
using UnityEngine.SceneManagement;

public class startmenu : MonoBehaviour
{
    [SerializeField] private string gamescenename;
    [SerializeField] private string setttingscenename;
    [SerializeField] private string menuscenename;

    public void play(){
        SceneManager.LoadScene(gamescenename);
    }
    public void settings(){
        SceneManager.LoadScene(setttingscenename);
    }
    public void menu(){
        SceneManager.LoadScene(menuscenename);
    }

    public void quit(){
        Application.Quit();
    }
}
