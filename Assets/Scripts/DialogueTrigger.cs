using UnityEngine;

public class DialogueTrigger : MonoBehaviour, IInteractable
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created\
    public GameObject DialogueBox;
    public Dialogue Script;
    public bool IsDialogueDone = true;
    public bool finish = false;

    public void Interact(){
        Debug.Log("67");
        if(IsDialogueDone){
            Debug.Log("67");
            Script.StartFromEvent();
            IsDialogueDone = false;
            
        }
       
    }
    void Start()
    {
        //Script = DialogueBox.GetComponent<Dialogue>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
}
