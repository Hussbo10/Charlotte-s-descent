using UnityEngine;
using UnityEngine.UI;


public class Pausemenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject menu;
    public AudioSource music;
    public Slider Sensitivity;
    public CameraMove camera;

    public float Sens = 400;
    
    void Start(){
        menu.SetActive(false);
        Sensitivity.onValueChanged.AddListener(delegate {ValueChangeCheck(); });

        Sensitivity.value = camera.sensX;
    }
    // Update is called once per frameyre
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape) && Time.timeScale == 1){
            menu.SetActive(true);
            music.Play();
            Time.timeScale = 0;
        }
    }
    public void resume(){
        menu.SetActive(false);
        music.Stop();
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    public void quit(){
        Application.Quit();
    }
    

    // Invoked when the value of the slider changes.
    public void ValueChangeCheck()
    {
        Sens = Sensitivity.value;
        camera.sensX = Sens;
        camera.sensY = Sens;
    }
}
