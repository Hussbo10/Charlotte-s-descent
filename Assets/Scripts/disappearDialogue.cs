using UnityEngine;

public class disappearDialogue : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public DialogueTrigger talk;
    public GameObject holder;
    public bool is_front;
    public DialogueTrigger back;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(talk.finish && is_front == false){
            holder.SetActive(false);

        }
        if(is_front){
            if(back.finish){
                holder.SetActive(false);
            }
        }
    }
}
